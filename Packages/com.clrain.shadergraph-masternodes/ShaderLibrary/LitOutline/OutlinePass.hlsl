// The added pass of Lit + Outline Pass. The master node draws it with the front faces culled, so all that shows is the rim of
// the enlarged back side.

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Unlit.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"

PackedVaryings vert(Attributes input)
{
    Varyings output = BuildVaryings(input);

    // Moves the vertex on the screen and not in the world, so the line has the same width at any distance.
    float2 pixelDirection = TransformWorldToHClipDir(output.normalWS).xy * _ScreenParams.xy;
    pixelDirection /= max(length(pixelDirection), 1e-5);
    float widthInPixels = _OutlineWidth * _ScreenParams.y / 1080;
    output.positionCS.xy += pixelDirection * widthInPixels * 2 / _ScreenParams.xy * output.positionCS.w;

    return PackVaryings(output);
}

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

    // Where the surface has a hole, the outline has one as well.
#if defined(_ALPHATEST_ON)
    SurfaceDescription graph = BuildSurfaceDescription(input);
    AlphaDiscard(graph.Alpha, graph.AlphaClipThreshold);
#endif
    LODFadeCrossFade(input.positionCS);

    // Adds fog and exposure.
    InputData inputData = (InputData)0;
    inputData.normalWS = input.normalWS;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
#if defined(DEBUG_DISPLAY)
    inputData.positionCS = input.positionCS;
#endif
    outColor = UniversalFragmentUnlit(inputData, _OutlineColor.rgb, 1);

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}
