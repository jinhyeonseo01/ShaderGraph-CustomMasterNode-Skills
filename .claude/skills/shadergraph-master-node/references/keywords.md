# Keywords

## multi_compile or shader_feature

| | `MultiCompile` | `ShaderFeature` |
|---|---|---|
| Variants in a build | all | only those used by materials in the build |
| Switched by | URP or a script, at run time | the material, in the editor |
| Examples | shadows, Forward+, a quality level | alpha clip, a feature toggle |

Everything that URP switches (`_MAIN_LIGHT_SHADOWS`, `_CLUSTER_LIGHT_LOOP`, ...) has to be `MultiCompile`. Each two-state keyword
doubles the variants of the pass. If the value is fixed when the graph is saved, use a define, which costs no variant:
`pass.defines = pass.defines.With("MY_FEATURE");`

## From the master node

Sample: `Editor/MasterNodes/LitKeywords/LitKeywordsSubTarget.cs`

```csharp
static readonly KeywordDescriptor s_Wet = new()
{
    displayName = "Wet", referenceName = "_WET",
    type = KeywordType.Boolean,
    definition = KeywordDefinition.MultiCompile,
    scope = KeywordScope.Global, // Shader.EnableKeyword works as well. Local: materials only.
};

protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader) => subShader.EditPasses(pass =>
{
    pass.keywords = pass.keywords.With(s_Wet);
    return pass;
});
```

Add it to every pass if it moves vertices or clips pixels, or the shadow and the depth will not match. If it only changes
color, limit it by `pass.lightMode`. The HLSL and Custom Function nodes test it with `#if defined(_WET)`.

## From a node

Sample: `Editor/Nodes/KeywordSwitchNode.cs`. Override `CollectShaderKeywords`. Only passes that use the node get the variants, and
the node works in stock URP master nodes too.

## Lights in Unlit

Sample: `Editor/MasterNodes/UnlitLights/UnlitLightsSubTarget.cs`, list `s_LightKeywords`, with a comment for each group.

URP's HLSL hides each light feature behind `#if`. Without the keyword the light nodes compile, but return a default: no
shadow, no additional lights. The minimum:

| Feature | `CoreKeywordDescriptors.` |
|---|---|
| Main light shadow | `MainLightShadows`, `ShadowsSoft` |
| Point and spot lights | `AdditionalLights`, `AdditionalLightShadows` |
| Forward+ and Deferred+ | `ClusterLightLoop` |
| Light layers, cookies | `LightLayers`, `LightCookies` |
| Lightmaps, shadow mask | `StaticLightmap`, `DirectionalLightmapCombined`, `LightmapShadowMixing`, `ShadowsShadowmask` |
| SSAO | `ScreenSpaceAmbientOcclusion` |

The sample wraps Lit, not Unlit, because Lit already has the defines and varyings for light. It removes Lit's own keywords with
`WithoutLighting()` and adds the list. To save variants, delete rows the project never uses.

In the graph, use the nodes under **Input > Lighting > CustomMasterNode - ...**. Take **Additional Lights** for the sum of all
lights. **Additional Light** gives one light by index.

Own light loops in HLSL must use `LIGHT_LOOP_BEGIN` / `LIGHT_LOOP_END`: in Forward+ the lights come from a cluster, so a plain
`for` over `GetAdditionalLightsCount()` finds none. `MasterNodes_AdditionalLights` in `ShaderLibrary/LightingNodes.hlsl` shows it.
