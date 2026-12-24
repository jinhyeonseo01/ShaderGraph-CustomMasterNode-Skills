#ifndef MASTER_NODES_TOON_LIGHTING_INCLUDED
#define MASTER_NODES_TOON_LIGHTING_INCLUDED

// The lighting model of Lit + Toon Lighting and Lit + Custom Blocks. ToonFragment takes the place of
// UniversalFragmentPBR in URP's Lighting.hlsl and has the same steps, which are the ones any lighting model needs.

#if defined(TOON_SHADES_4)
    #define TOON_STEPS 3
#elif defined(TOON_SHADES_3)
    #define TOON_STEPS 2
#else
    #define TOON_STEPS 1
#endif

struct ToonShading
{
    half3 shadeColor; // The surface where the main light does not reach it.
    half threshold;   // 0..1: how much light it takes to reach the next tone.
    half softness;    // The width of the blend between two tones.
};

ToonShading DefaultToonShading()
{
    ToonShading toon;
    toon.shadeColor = 0;
    toon.threshold = 0.3;
    toon.softness = 0.03;
    return toon;
}

// Turns a smooth 0..1 into steps.
half ToonSteps(half value, ToonShading toon)
{
    half softness = clamp(toon.softness, 0.001, 0.5);
    half threshold = clamp(toon.threshold, softness, 1 - softness);
    half scaled = saturate(value) * TOON_STEPS;
    return (floor(scaled) + smoothstep(threshold - softness, threshold + softness, frac(scaled))) / TOON_STEPS;
}

// One light. The distance attenuation stays smooth: steps would cut off weak lights.
half3 ToonLight(Light light, InputData inputData, SurfaceData surface, half3 shadeColor, ToonShading toon)
{
    half lit = ToonSteps(dot(inputData.normalWS, light.direction) * light.shadowAttenuation, toon);

    float3 halfVector = SafeNormalize(float3(light.direction) + float3(inputData.viewDirectionWS));
    half highlight = pow(saturate(dot(inputData.normalWS, halfVector)), exp2(10 * surface.smoothness + 1));
    highlight = smoothstep(0.5 - toon.softness, 0.5 + toon.softness, highlight) * surface.smoothness * lit;
#if defined(_SPECULAR_SETUP)
    half3 highlightColor = surface.specular;
#else
    half3 highlightColor = lerp(half3(1, 1, 1), surface.albedo, surface.metallic);
#endif

    return light.color * light.distanceAttenuation * (lerp(shadeColor, surface.albedo, lit) + highlightColor * highlight);
}

URP_LIGHT_ACCUM4 ToonFragment(InputData inputData, SurfaceData surface, ToonShading toon)
{
#if defined(_RECEIVE_SHADOWS_OFF)
    const bool receiveShadows = false;
#else
    const bool receiveShadows = true;
#endif
#if defined(_SURFACE_TYPE_TRANSPARENT)
    const bool isTransparent = true;
#else
    const bool isTransparent = false;
#endif

    // The views of the Rendering Debugger.
#if defined(DEBUG_DISPLAY)
    BRDFData brdfData = InitializeBRDFData(surface, false, false);
    float4 debugColor;
    if (CanDebugOverrideOutputColor(inputData, surface, brdfData, debugColor))
        return CompensateDebugColorForPreExposure(debugColor);
#endif

    // 1. What all lights share.
    half4 shadowMask = CalculateShadowMask(inputData);
    AmbientOcclusionFactor occlusion = CreateAmbientOcclusionFactor(inputData, surface, isTransparent);
    uint renderingLayers = GetMeshRenderingLayer();

    // 2. Main light and ambient light.
    Light mainLight = GetMainLight(inputData, shadowMask, occlusion, receiveShadows, isTransparent);
    MixRealtimeAndBakedGI(mainLight, inputData.normalWS, inputData.bakedGI);

    URP_LIGHT_ACCUM3 color = surface.emission + inputData.bakedGI * surface.albedo * occlusion.indirectAmbientOcclusion;
    if (IsMatchingLightLayer(mainLight, renderingLayers))
        color += ToonLight(mainLight, inputData, surface, toon.shadeColor, toon);

    // 3. Additional lights. The macros hide the difference between Forward, which has a list of lights per object, and
    // Forward+, which has one per screen tile. In Forward+ the directional lights need a loop of their own.
#if defined(_ADDITIONAL_LIGHTS)
    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
    {
        CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
        Light light = GetAdditionalLight(lightIndex, inputData, shadowMask, occlusion, receiveShadows, isTransparent);
        if (IsMatchingLightLayer(light, renderingLayers))
            color += ToonLight(light, inputData, surface, 0, toon);
    }
    #endif

    uint lightCount = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(lightCount)
        Light light = GetAdditionalLight(lightIndex, inputData, shadowMask, occlusion, receiveShadows, isTransparent);
        if (IsMatchingLightLayer(light, renderingLayers))
            color += ToonLight(light, inputData, surface, 0, toon);
    LIGHT_LOOP_END
#endif

#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    color += inputData.vertexLighting * surface.albedo;
#endif

    return URP_LIGHT_ACCUM4(color, surface.alpha);
}

#endif
