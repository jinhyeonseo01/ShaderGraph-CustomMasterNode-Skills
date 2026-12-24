# Passes and HLSL

## Which pass, which file

`pass.lightMode` tells passes apart. Files are in URP's `Editor/ShaderGraph/Includes/`.

| `lightMode` | Drawn by | File of Lit | File of Unlit |
|---|---|---|---|
| `UniversalForward` | Forward, Forward+; transparent objects in Deferred | `PBRForwardPass.hlsl` | `UnlitPass.hlsl` |
| `UniversalForwardOnly` | the same, and opaque objects in Deferred after the light | `PBRForwardPass.hlsl` | `UnlitPass.hlsl` |
| `UniversalGBuffer` | Deferred, Deferred+ | `PBRGBufferPass.hlsl` | `UnlitGBufferPass.hlsl` |
| `ShadowCaster` | shadow maps | `ShadowCasterPass.hlsl` | the same |
| `DepthOnly`, `DepthNormals`, `DepthNormalsOnly` | depth prepass, SSAO | `DepthOnlyPass.hlsl`, `DepthNormalsOnlyPass.hlsl` | the same |
| `Meta` | lightmap baking | `LightingMetaPass.hlsl` | |
| `Universal2D` | 2D Renderer | `PBR2DPass.hlsl` | |
| `MotionVectors`, `SceneSelectionPass`, `Picking` | TAA, motion blur, editor | leave them alone | |
| `SRPDefaultUnlit` | every path, in addition to the others | free for a pass of your own | |

`EditPasses(pass => null)` removes a pass.

## Three ways to change a pass, from small to large

**1. Swap one function.** Sample: `ShaderLibrary/LitToon/ForwardPass.hlsl`. Define a macro with the name of a function
that URP's file calls, include URP's file, undefine it. Fog, decals and debug views stay URP's.

```hlsl
URP_LIGHT_ACCUM4 MyLighting(InputData inputData, SurfaceData surface) { /* ... */ }

#define UniversalFragmentPBR MyLighting
#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBRForwardPass.hlsl"
#undef UniversalFragmentPBR
```

Swapping `BuildSurfaceDescription` the same way gives access to the output of the graph. Use a macro only for a function
that URP's file calls, not for one that it defines.

**2. Write the fragment function.** Sample: `ShaderLibrary/LitCustomPasses/ForwardPass.hlsl`. Rename URP's `frag` while its file is
included, keep `vert` and the helpers, and write a new `frag`. The sample lists the steps in order (graph, alpha, geometry, decals,
lighting, fog) with a comment on each.

**3. Write the whole file.** Sample: `ShaderLibrary/UnlitLightsPass.hlsl`, `ShaderLibrary/LitOutline/OutlinePass.hlsl`.

All three are connected in the same way:

```csharp
pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", "Assets/MyMasterNodes/ShaderLibrary/MyForwardPass.hlsl");
```

What the HLSL can use:

- `Varyings` only has the fields that something asks for. If your fragment reads one, list it in `pass.requiredFields`
  (`StructFields.Varyings.normalWS`). Add to the existing fields unless you replace the whole file.
- `SurfaceDescription` only has the blocks in `pass.validPixelBlocks`. To read another, add it there.
- Set `pass.referenceName = "SHADERPASS_UNLIT"` if the pass does no lighting of its own, as the outline does.

## Own lighting and Deferred

Derive from `ForwardOnlyLitSubTarget` and override `ModifyForward`. See `LitToonSubTarget.cs`. If a custom Lit looks gray,
black or like stock Lit in Deferred only, it is still in the GBuffer.

## Add a pass

Sample: `Editor/MasterNodes/LitOutline/LitOutlineSubTarget.cs`

1. Copy the descriptor of the forward pass. It is a struct, so changing the copy is safe.
2. Set `displayName`, `lightMode = "SRPDefaultUnlit"`, `validPixelBlocks`, `requiredFields`, `renderStates`, and remove light
   keywords with `WithoutLighting()`.
3. `subShader.passes = new PassCollection { subShader.passes, pass };`

URP draws **one** pass per light mode, so a second `UniversalForward` pass is never drawn. For a second extra pass, use a light mode of
your own and draw it with a Render Objects renderer feature. Passes that URP already has can be added as they are, for example
`CorePasses.ShadowCaster(target)` in `SpriteMainLight`.

A new `SpriteRenderer` does not cast shadows, even with this pass. Set `shadowCastingMode = ShadowCastingMode.On` on it, give the
sprites different Z positions, and draw them with the Universal Renderer: the 2D Renderer has no main light.

## Material properties of the master node

Override `CollectShaderProperties`, as `LitOutline` does. Shader Graph puts them in `Properties` and in the constant buffer of every
pass, which the SRP Batcher needs. Do not declare them in HLSL again. The material inspector of Shader Graph only draws Blackboard
properties, so add a `ShaderGUI` with `context.AddCustomEditorForRenderPipeline(...)` **before** `base.Setup`. See `LitOutlineGUI.cs`.
