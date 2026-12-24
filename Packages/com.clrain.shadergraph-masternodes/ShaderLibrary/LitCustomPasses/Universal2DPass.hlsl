// The pass of Lit + Custom Passes that the 2D Renderer draws. It has no lights.
// URP's version writes Base Color only. This one adds Emission, so that glowing parts do not disappear in 2D.
// For that, LitCustomPassesSubTarget.cs adds the Emission block to the blocks that this pass evaluates.

PackedVaryings vert(Attributes input)
{
    return PackVaryings(BuildVaryings(input));
}

half4 frag(PackedVaryings packedInput) : SV_Target
{
    Varyings input = UnpackVaryings(packedInput);
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    SurfaceDescription graph = BuildSurfaceDescription(input);

    half alpha = 1;
#if defined(_ALPHATEST_ON) || defined(_SURFACE_TYPE_TRANSPARENT)
    alpha = graph.Alpha;
#endif
#if defined(_ALPHATEST_ON)
    clip(alpha - graph.AlphaClipThreshold);
#endif

    return half4(graph.BaseColor + graph.Emission, alpha);
}
