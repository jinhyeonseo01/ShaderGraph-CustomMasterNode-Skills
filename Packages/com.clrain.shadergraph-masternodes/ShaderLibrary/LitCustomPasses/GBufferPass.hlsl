// The GBuffer pass of Lit + Custom Passes: opaque objects in Deferred and Deferred+.
// It does not light the surface. It stores the material, and URP adds the lights later for the whole screen. So a
// change of the material works here, but a lighting model of your own needs a forward pass (see Unlit + Lights).

// As in ForwardPass.hlsl, take everything but the fragment function from URP.
#define frag UrpGBufferFrag
#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBRGBufferPass.hlsl"
#undef frag

#include "Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitCustomPasses/Surface.hlsl"

GBufferFragOutput frag(PackedVaryings packedInput)
{
    Varyings input = UnpackVaryings(packedInput);
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    // 1. Run the graph.
    SurfaceDescription graph = BuildSurfaceDescription(input);

    // 2. Alpha clipping and LOD cross fade. Transparent objects never get here.
#if defined(_ALPHATEST_ON)
    clip(graph.Alpha - graph.AlphaClipThreshold);
#endif
    LODFadeCrossFade(input.positionCS);

    // 3. Geometry and material, as in the forward pass.
    InputData inputData;
    InitializeInputData(input, graph, inputData);
#ifdef VARYINGS_NEED_TEXCOORD0
    SETUP_DEBUG_TEXTURE_DATA(inputData, input.texCoord0);
#else
    SETUP_DEBUG_TEXTURE_DATA_NO_UV(inputData);
#endif

    SurfaceData surface = CreateSurfaceData(graph, 1);
#if defined(_DBUFFER)
    ApplyDecalToSurfaceData(input.positionCS, surface, inputData);
#endif
    ModifySurface(inputData, surface);

    // 4. Ambient light, reflections and emission do not depend on a light, so they are finished here.
    InitializeBakedGIData(input, inputData);
    BRDFData brdf;
    InitializeBRDFData(surface, brdf);
    Light mainLight = GetMainLight(inputData.shadowCoord, inputData.positionWS, inputData.shadowMask);
    MixRealtimeAndBakedGI(mainLight, inputData.normalWS, inputData.bakedGI);
    URP_LIGHT_ACCUM3 color = GlobalIllumination(brdf, (BRDFData)0, 0, inputData.bakedGI, surface.occlusion,
        inputData.positionWS, inputData.normalWS, inputData.viewDirectionWS, inputData.normalizedScreenSpaceUV);
    color = ClampExposed(inputData.preExposureMultiplier * (surface.emission + color));

    // 5. Pack everything into the GBuffer.
    return PackGBuffersBRDFData(brdf, inputData, surface.smoothness, color, surface.occlusion);
}
