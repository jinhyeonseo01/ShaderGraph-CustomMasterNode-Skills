// The forward pass of Lit + Custom Passes: Forward, Forward+, and transparent objects in Deferred.

// URP's file brings vert(), InitializeInputData() and InitializeBakedGIData(). Only its fragment function is not
// wanted, so it gets another name while the file is included. This way nothing of URP has to be copied.
#define frag UrpForwardFrag
#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBRForwardPass.hlsl"
#undef frag

#include "Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitCustomPasses/Surface.hlsl"

void frag(
    PackedVaryings packedInput
    , out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    Varyings input = UnpackVaryings(packedInput);
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

#if defined(_SURFACE_TYPE_TRANSPARENT)
    const bool isTransparent = true;
#else
    const bool isTransparent = false;
#endif

    // 1. Run the graph.
    SurfaceDescription graph = BuildSurfaceDescription(input);

    // 2. Alpha and LOD cross fade, which may discard the pixel.
#if defined(_ALPHATEST_ON)
    half alpha = AlphaDiscard(graph.Alpha, graph.AlphaClipThreshold);
#elif defined(_SURFACE_TYPE_TRANSPARENT)
    half alpha = graph.Alpha;
#else
    half alpha = 1;
#endif
    LODFadeCrossFade(input.positionCS);

    // 3. Geometry (position, normal, shadow coordinate) and material.
    InputData inputData;
    InitializeInputData(input, graph, inputData);
#ifdef VARYINGS_NEED_TEXCOORD0
    SETUP_DEBUG_TEXTURE_DATA(inputData, input.texCoord0);
#else
    SETUP_DEBUG_TEXTURE_DATA_NO_UV(inputData);
#endif

    SurfaceData surface = CreateSurfaceData(graph, alpha);
    surface.albedo = AlphaModulate(surface.albedo, surface.alpha);
#if defined(_DBUFFER) && !defined(_SURFACE_TYPE_TRANSPARENT)
    ApplyDecalToSurfaceData(input.positionCS, surface, inputData);
#endif
    ModifySurface(inputData, surface);

    // 4. Lighting. Replace UniversalFragmentPBR to light the surface in your own way.
    InitializeBakedGIData(input, inputData, isTransparent);
    URP_LIGHT_ACCUM4 color = UniversalFragmentPBR(inputData, surface);

    // 5. Fog and output.
    color.rgb = ClampExposed(inputData.preExposureMultiplier * BlendDistanceFog(color.rgb, input.positionCS));
#if defined(_SURFACE_TYPE_TRANSPARENT) && defined(_TRANSPARENT_RECEIVE_FOG)
    color.rgb = MixVolumetricFog(color.rgb, color.a, VolumetricFogBlendModeFromDefines(), false, input.positionCS);
#endif
    color.a = OutputAlpha(color.a, isTransparent);
    outColor = color;

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}
