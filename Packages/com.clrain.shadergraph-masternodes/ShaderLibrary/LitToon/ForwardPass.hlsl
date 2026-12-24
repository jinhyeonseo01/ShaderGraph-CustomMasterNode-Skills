// The forward pass of Lit + Toon Lighting and Lit + Custom Blocks. URP's fragment function runs as it is, but two of the
// functions that it calls are ours. This needs less code than a fragment function of your own (see LitCustomPasses), and
// fog, decals and the like stay up to date with URP.

#include "Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitToon/ToonLighting.hlsl"

// SurfaceData of URP has no room for values of our own, so they take another way: a variable per pixel.
static ToonShading s_Toon;

// Runs the graph and keeps what only the toon lighting reads.
SurfaceDescription RunGraph(Varyings input)
{
    SurfaceDescription graph = BuildSurfaceDescription(input);
    s_Toon = DefaultToonShading();
#if defined(TOON_CUSTOM_BLOCKS) // Set by LitCustomBlocksSubTarget.cs, which adds these blocks to the master stack.
    s_Toon.shadeColor = graph.ShadeColor;
    s_Toon.threshold = graph.ShadeThreshold;
    s_Toon.softness = graph.ShadeSoftness;
#endif
    return graph;
}

URP_LIGHT_ACCUM4 LightSurface(InputData inputData, SurfaceData surface)
{
    return ToonFragment(inputData, surface, s_Toon);
}

#define BuildSurfaceDescription RunGraph
#define UniversalFragmentPBR LightSurface
#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBRForwardPass.hlsl"
#undef BuildSurfaceDescription
#undef UniversalFragmentPBR
