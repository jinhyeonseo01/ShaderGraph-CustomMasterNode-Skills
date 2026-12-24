// The forward pass of Unlit + Lights. It takes the place of URP's PBRForwardPass.hlsl: Base Color is written as it
// is, and all lighting comes from the nodes of the graph. Modelled on URP's own UnlitPass.hlsl.

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Unlit.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/VolumetricFogBlendMode.hlsl"

// Only the Rendering Debugger reads this.
InputData CreateDebugInputData(Varyings input)
{
    InputData inputData = (InputData)0;
    inputData.positionWS = input.positionWS;
    inputData.normalWS = NormalizeNormalPerPixel(input.normalWS);
    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
    inputData.shadowMask = half4(1, 1, 1, 1);
    #if defined(DEBUG_DISPLAY)
    inputData.positionCS = input.positionCS;
    #endif
    return inputData;
}

PackedVaryings vert(Attributes input)
{
    return PackVaryings(BuildVaryings(input));
}

void frag(
    PackedVaryings packedInput
    , out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    Varyings unpacked = UnpackVaryings(packedInput);
    UNITY_SETUP_INSTANCE_ID(unpacked);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(unpacked);

    // This runs the graph.
    SurfaceDescription surfaceDescription = BuildSurfaceDescription(unpacked);

#if defined(_SURFACE_TYPE_TRANSPARENT)
    bool isTransparent = true;
#else
    bool isTransparent = false;
#endif

#if defined(_ALPHATEST_ON)
    half alpha = AlphaDiscard(surfaceDescription.Alpha, surfaceDescription.AlphaClipThreshold);
#elif defined(_SURFACE_TYPE_TRANSPARENT)
    half alpha = surfaceDescription.Alpha;
#else
    half alpha = half(1.0);
#endif

    LODFadeCrossFade(unpacked.positionCS);

    half3 color = AlphaModulate(surfaceDescription.BaseColor, alpha);

#if defined(_DBUFFER) && !defined(_SURFACE_TYPE_TRANSPARENT)
    ApplyDecalToBaseColor(unpacked.positionCS, color);
#endif

    InputData inputData = CreateDebugInputData(unpacked);
    #ifdef VARYINGS_NEED_TEXCOORD0
        SETUP_DEBUG_TEXTURE_DATA(inputData, unpacked.texCoord0);
    #else
        SETUP_DEBUG_TEXTURE_DATA_NO_UV(inputData);
    #endif

    half4 finalColor = UniversalFragmentUnlit(inputData, color, alpha);

#if defined(UNLIT_LIGHTS_DEFAULT_SSAO)
    finalColor.rgb *= GetScreenSpaceAmbientOcclusion(inputData.normalizedScreenSpaceUV, isTransparent).directAmbientOcclusion;
#endif

    // After occlusion, because a surface that glows is not darkened by its surroundings.
    finalColor.rgb += surfaceDescription.Emission;
    finalColor.a = OutputAlpha(finalColor.a, isTransparent);

#if defined(_SURFACE_TYPE_TRANSPARENT) && defined(_TRANSPARENT_RECEIVE_FOG)
    finalColor.rgb = MixVolumetricFog(finalColor.rgb, finalColor.a, VolumetricFogBlendModeFromDefines(), false, unpacked.positionCS);
#endif

    outColor = finalColor;

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}
