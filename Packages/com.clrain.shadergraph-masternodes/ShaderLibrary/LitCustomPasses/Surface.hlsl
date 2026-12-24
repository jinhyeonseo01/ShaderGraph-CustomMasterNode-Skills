#ifndef MASTER_NODES_LIT_CUSTOM_SURFACE_INCLUDED
#define MASTER_NODES_LIT_CUSTOM_SURFACE_INCLUDED

// Shared by the forward pass and the GBuffer pass of Lit + Custom Passes.
// A surface has to look the same in every rendering path, so what changes it belongs here and not in one pass.

// Copies the blocks of the master stack into URP's own structure.
SurfaceData CreateSurfaceData(SurfaceDescription graph, half alpha)
{
    SurfaceData surface = (SurfaceData)0;
    surface.albedo = graph.BaseColor;
    surface.smoothness = saturate(graph.Smoothness);
    surface.occlusion = graph.Occlusion;
    surface.emission = graph.Emission;
    surface.alpha = saturate(alpha);

#ifdef _SPECULAR_SETUP
    surface.specular = graph.Specular;
    surface.metallic = 1;
#else
    surface.metallic = saturate(graph.Metallic);
#endif

#if defined(_NORMALMAP) && defined(_NORMAL_DROPOFF_TS)
    surface.normalTS = graph.NormalTS;
#endif

#ifdef _CLEARCOAT
    surface.clearCoatMask = saturate(graph.CoatMask);
    surface.clearCoatSmoothness = saturate(graph.CoatSmoothness);
#else
    surface.clearCoatSmoothness = 1;
#endif
    return surface;
}

// >>> Your code goes here. It runs after the graph and before URP's lighting.
void ModifySurface(InputData inputData, inout SurfaceData surface)
{
#if defined(LIT_CUSTOM_PASSES_RIM_LIGHT) // Set by the Rim Light toggle in LitCustomPassesSubTarget.cs.
    half rim = 1 - saturate(dot(inputData.normalWS, inputData.viewDirectionWS));
    surface.emission += half3(0.2, 0.5, 1.0) * (rim * rim * rim * rim);
#endif
}

#endif
