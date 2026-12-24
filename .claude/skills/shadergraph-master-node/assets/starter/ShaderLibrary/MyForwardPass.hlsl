// URP's forward pass of Lit, with one function in between: MyLighting runs in place of UniversalFragmentPBR, changes the
// surface, and then calls it. Everything else (graph, decals, fog, output) stays URP's.

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

URP_LIGHT_ACCUM4 MyLighting(InputData inputData, SurfaceData surface)
{
#if defined(MY_LIT_TINT) // Set by the Tint toggle in MyLitSubTarget.cs.
    // >>> Your code goes here.
    surface.albedo *= half3(1.0, 0.6, 0.4);
#endif
    return UniversalFragmentPBR(inputData, surface);
}

#define UniversalFragmentPBR MyLighting
#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBRForwardPass.hlsl"
#undef UniversalFragmentPBR
