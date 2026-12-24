#ifndef MASTER_NODES_LIGHTING_NODES_INCLUDED
#define MASTER_NODES_LIGHTING_NODES_INCLUDED

// The functions behind the nodes in Editor/Nodes. A node only declares its ports and calls one of these, so the
// lighting code can be read, edited and debugged as a normal HLSL file.
//
// None of the light functions apply screen space ambient occlusion. That is the job of the Ambient Occlusion node,
// so a graph decides once where occlusion goes instead of getting it several times.

#if defined(SHADERGRAPH_PREVIEW)

// Previews are drawn without the URP light data, so every function returns a fixed light from the upper left.

void MasterNodes_PreviewLight(out float3 direction, out float4 color, out float distanceAttenuation,
    out float shadowAttenuation, out float layerMatch)
{
    direction = float3(-0.707, 0.707, 0);
    color = 1;
    distanceAttenuation = 1;
    shadowAttenuation = 1;
    layerMatch = 1;
}

void MasterNodes_MainLight(float3 positionWS, float2 lightmapUV, out float3 direction, out float4 color,
    out float distanceAttenuation, out float shadowAttenuation, out float layerMatch)
{
    MasterNodes_PreviewLight(direction, color, distanceAttenuation, shadowAttenuation, layerMatch);
}

void MasterNodes_MainLightDirect(float3 positionWS, float4 shadowCoord, float4 shadowMask, out float3 direction,
    out float4 color, out float distanceAttenuation, out float shadowAttenuation, out float layerMatch)
{
    MasterNodes_PreviewLight(direction, color, distanceAttenuation, shadowAttenuation, layerMatch);
}

void MasterNodes_AdditionalLight(float index, float3 positionWS, float4 shadowMask, out float3 direction,
    out float4 color, out float distanceAttenuation, out float shadowAttenuation, out float layerMatch)
{
    MasterNodes_PreviewLight(direction, color, distanceAttenuation, shadowAttenuation, layerMatch);
}

void MasterNodes_AdditionalLights(float3 positionWS, float3 normalWS, float3 viewDirectionWS, float smoothness,
    float4 shadowMask, out float3 diffuse, out float3 specular)
{
    diffuse = 0;
    specular = 0;
}

float4 MasterNodes_ShadowCoord(float3 positionWS) { return 0; }
float4 MasterNodes_ShadowMask(float2 lightmapUV) { return 1; }
float3 MasterNodes_AmbientSH(float3 normalWS) { return 1; }
float3 MasterNodes_MixRealtimeAndBakedGI(float shadowAttenuation, float3 normalWS, float3 bakedGI) { return bakedGI; }

void MasterNodes_AmbientOcclusion(float2 screenUV, out float direct, out float indirect)
{
    direct = 1;
    indirect = 1;
}

#else

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// Material settings. URP takes them as arguments, so that one function serves both cases.
#if defined(_RECEIVE_SHADOWS_OFF)
static const bool k_MasterNodesReceiveShadows = false;
#else
static const bool k_MasterNodesReceiveShadows = true;
#endif

#if defined(_SURFACE_TYPE_TRANSPARENT)
static const bool k_MasterNodesTransparent = true;
#else
static const bool k_MasterNodesTransparent = false;
#endif

void MasterNodes_UnpackLight(Light light, out float3 direction, out float4 color, out float distanceAttenuation,
    out float shadowAttenuation, out float layerMatch)
{
    direction = light.direction;
    color = float4(light.color, 1);
    distanceAttenuation = light.distanceAttenuation;
    shadowAttenuation = light.shadowAttenuation;
    // A layer mask is a 32 bit pattern, which a graph port (a float) cannot carry. So compare it here.
    layerMatch = IsMatchingLightLayer(light, GetMeshRenderingLayer()) ? 1 : 0;
}

float4 MasterNodes_ShadowCoord(float3 positionWS)
{
    return MainLightShadowsAvailable() ? TransformWorldToShadowCoord(positionWS, k_MasterNodesTransparent) : float4(0, 0, 0, 0);
}

// lightmapUV is the UV1 of the mesh, before the lightmap scale and offset.
float4 MasterNodes_ShadowMask(float2 lightmapUV)
{
    return SampleShadowMask(TransformLightmapUV(lightmapUV, unity_LightmapST));
}

void MasterNodes_MainLightDirect(float3 positionWS, float4 shadowCoord, float4 shadowMask, out float3 direction,
    out float4 color, out float distanceAttenuation, out float shadowAttenuation, out float layerMatch)
{
    Light light = GetMainLight(shadowCoord, positionWS, half4(shadowMask), k_MasterNodesReceiveShadows, k_MasterNodesTransparent);
    MasterNodes_UnpackLight(light, direction, color, distanceAttenuation, shadowAttenuation, layerMatch);
}

void MasterNodes_MainLight(float3 positionWS, float2 lightmapUV, out float3 direction, out float4 color,
    out float distanceAttenuation, out float shadowAttenuation, out float layerMatch)
{
    MasterNodes_MainLightDirect(positionWS, MasterNodes_ShadowCoord(positionWS), MasterNodes_ShadowMask(lightmapUV),
        direction, color, distanceAttenuation, shadowAttenuation, layerMatch);
}

// The macro LIGHT_LOOP_BEGIN reads these two fields from a variable that must be called inputData.
InputData MasterNodes_LightLoopInput(float3 positionWS)
{
    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.normalizedScreenSpaceUV = ComputeNormalizedDeviceCoordinates(positionWS, GetWorldToHClipMatrix());
    return inputData;
}

// Finds the n-th additional light. Returns false if fewer lights reach this position.
bool MasterNodes_FindAdditionalLight(uint n, float3 positionWS, out uint foundIndex)
{
#if USE_CLUSTER_LIGHT_LOOP
    // Forward+ has no light list per object: an index would name a light of the whole scene. So walk through the
    // directional lights and the cluster of this pixel, and count the lights that really reach it.
    foundIndex = 0;
    uint directionalCount = min(uint(URP_FP_DIRECTIONAL_LIGHTS_COUNT), uint(MAX_VISIBLE_LIGHTS));
    if (n < directionalCount)
    {
        foundIndex = n;
        return true;
    }

    uint count = directionalCount;
    bool found = false;
    InputData inputData = MasterNodes_LightLoopInput(positionWS);
    LIGHT_LOOP_BEGIN(0)
        if (!found && GetAdditionalLight(lightIndex, positionWS).distanceAttenuation > 0)
        {
            if (count == n)
            {
                foundIndex = lightIndex;
                found = true;
            }
            count++;
        }
    LIGHT_LOOP_END
    return found;
#else
    // The index is not checked by URP: beyond the count it returns some light twice.
    foundIndex = n;
    return n < uint(GetAdditionalLightsCount());
#endif
}

void MasterNodes_AdditionalLight(float index, float3 positionWS, float4 shadowMask, out float3 direction,
    out float4 color, out float distanceAttenuation, out float shadowAttenuation, out float layerMatch)
{
    Light light = (Light)0;
    uint lightIndex;
    if (MasterNodes_FindAdditionalLight(uint(max(index, 0)), positionWS, lightIndex))
        light = GetAdditionalLight(lightIndex, positionWS, half4(shadowMask), k_MasterNodesReceiveShadows);
    MasterNodes_UnpackLight(light, direction, color, distanceAttenuation, shadowAttenuation, layerMatch);
}

void MasterNodes_AddLight(Light light, float3 normalWS, float3 viewDirectionWS, float specularPower,
    inout float3 diffuse, inout float3 specular)
{
    if (!IsMatchingLightLayer(light, GetMeshRenderingLayer()))
        return;

    half3 color = light.color * (light.distanceAttenuation * light.shadowAttenuation);
    diffuse += LightingLambert(color, light.direction, half3(normalWS));
    specular += LightingSpecular(color, light.direction, half3(normalWS), half3(viewDirectionWS), half4(1, 1, 1, 0), half(specularPower));
}

// All additional lights of this pixel, in every rendering path.
void MasterNodes_AdditionalLights(float3 positionWS, float3 normalWS, float3 viewDirectionWS, float smoothness,
    float4 shadowMask, out float3 diffuse, out float3 specular)
{
    diffuse = 0;
    specular = 0;
    normalWS = SafeNormalize(normalWS);
    viewDirectionWS = SafeNormalize(viewDirectionWS);
    float specularPower = exp2(10 * saturate(smoothness) + 1); // As in URP's Simple Lit.

#if USE_CLUSTER_LIGHT_LOOP
    // Directional lights are not part of the clusters.
    [loop] for (uint lightIndex = 0; lightIndex < min(uint(URP_FP_DIRECTIONAL_LIGHTS_COUNT), uint(MAX_VISIBLE_LIGHTS)); lightIndex++)
    {
        CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
        Light light = GetAdditionalLight(lightIndex, positionWS, half4(shadowMask), k_MasterNodesReceiveShadows);
        MasterNodes_AddLight(light, normalWS, viewDirectionWS, specularPower, diffuse, specular);
    }
#endif

    InputData inputData = MasterNodes_LightLoopInput(positionWS);
    uint lightCount = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(lightCount)
        Light light = GetAdditionalLight(lightIndex, positionWS, half4(shadowMask), k_MasterNodesReceiveShadows);
        MasterNodes_AddLight(light, normalWS, viewDirectionWS, specularPower, diffuse, specular);
    LIGHT_LOOP_END
}

// Direct occlusion belongs on direct light, indirect occlusion on ambient light and baked GI.
void MasterNodes_AmbientOcclusion(float2 screenUV, out float direct, out float indirect)
{
    AmbientOcclusionFactor factor = GetScreenSpaceAmbientOcclusion(screenUV, k_MasterNodesTransparent);
    direct = factor.directAmbientOcclusion;
    indirect = factor.indirectAmbientOcclusion;
}

// Ambient light from the light probes of the object or from the environment. Lightmaps and Adaptive Probe Volumes
// are not part of it: use Shader Graph's Baked GI node for those.
float3 MasterNodes_AmbientSH(float3 normalWS)
{
    return SampleSH(half3(normalWS));
}

// With Subtractive lighting, darkens the lightmap where a moving object blocks the main light.
float3 MasterNodes_MixRealtimeAndBakedGI(float shadowAttenuation, float3 normalWS, float3 bakedGI)
{
    Light light = GetMainLight();
    light.shadowAttenuation = half(shadowAttenuation);
    URP_LIGHT_ACCUM3 result = bakedGI;
    MixRealtimeAndBakedGI(light, half3(normalWS), result);
    return result;
}

#endif
#endif
