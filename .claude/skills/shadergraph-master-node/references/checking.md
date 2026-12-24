# Checking and debugging

## Steps

1. **Compile.** Let Unity recompile and read the Console. Errors in this code show up as errors of
   `Unity.RenderPipelines.Universal.Editor`.
2. **Create a graph** from the menu item of the master node, or set **Graph Inspector > Universal > Material** in a graph.
3. **Reimport** the graphs that use the master node (right click > Reimport) if the source GUID was wrong or missing before.
4. **Read the generated shader**: select the graph asset > **View Generated Shader**. Search for the new include, keyword or define,
   and check that it is in the intended passes only.
5. **Compile the variants.** Unity compiles on demand, so a graph without errors may still have broken variants.
   `ShaderCompileTests.cs` compiles every pass with the keyword sets that URP combines.
6. **Look at it** in Forward, Forward+ and Deferred (Universal Renderer asset > Rendering Path), opaque and transparent, with a shadow on it and
   with a point light. `RenderPathTests.cs` compares the paths in code.

The tests are in `Assets/Tests/Editor/` of the repository, not in the installed package. See
https://github.com/jinhyeonseo01/Unity-CustomShaderGraph-Unlit-With-ShadowLight.

Steps 1 to 5 as an editor script (public API only, so it can be in any Editor folder):

```csharp
AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
foreach (var m in ShaderUtil.GetShaderMessages(shader)) Debug.Log($"{m.severity} {m.file}:{m.line} {m.message}");
var subShader = ShaderUtil.GetShaderData(shader).GetSubshader(0);
for (int i = 0; i < subShader.PassCount; i++)
{
    var pass = subShader.GetPass(i);
    var result = pass.CompileVariant(ShaderType.Fragment, new[] { "_MAIN_LIGHT_SHADOWS", "_CLUSTER_LIGHT_LOOP" },
        ShaderCompilerPlatform.D3D, BuildTarget.StandaloneWindows64); // using UnityEditor.Rendering
    Debug.Log($"{pass.Name}: {result.Success}, has my file: {pass.SourceCode.Contains("MyForwardPass.hlsl")}");
}
```

If the Unity MCP or CLI is connected, run the same through it instead of asking the user to click.

## Symptoms

| Symptom | Cause |
|---|---|
| Type is internal / not found | The `.asmref` is missing, not in the folder or a parent, or a nearer `.asmdef` takes the file |
| Master node not in the Material list | Compile error, abstract class, or no parameterless constructor |
| Editing the class changes nothing | `kSourceCodeGuid` is not the GUID of that file. Fix it and reimport the graph |
| "The pass does not include ..." | Wrong pass, or a URP update renamed the file. Look at the pass in URP's SubTarget |
| Stock Lit changed as well | A shared collection was changed in place. Use `PassEditing` |
| No shadow or no point lights in Unlit | Light keywords are missing: [keywords.md](keywords.md) |
| Point lights missing or wrong in Forward+ only | `ClusterLightLoop` is missing, or a plain `for` instead of `LIGHT_LOOP_BEGIN` |
| Wrong in Deferred only | Own light in the GBuffer: use `ForwardOnlyLitSubTarget` |
| Own pass is not drawn | Another pass of the shader has the same light mode, or URP does not draw that light mode |
| `SurfaceDescription` has no member | The block is not in `validPixelBlocks` of that pass |
| `Varyings` has no member | The field is not in `requiredFields` of that pass |
| Property of the master node not in the material inspector | It needs a `ShaderGUI`: [passes.md](passes.md) |
| Decals or SSAO missing when wrapping Unlit | URP adds `UNLIT_DEFAULT_DECAL_BLENDING` and `UNLIT_DEFAULT_SSAO` only to its own class. Add both defines |
| Graphs are pink after an update of URP | Read the first Console error. Compare with the current URP SubTarget and Includes |

## Without the package

To ship a master node that does not depend on the samples, copy the files it uses from `Editor/Core/` (at least
`WrapperSubTarget.cs` and `PassEditing.cs`) into your folder and keep the license notice. Give them your own namespace and new GUIDs, and update the
`new GUID("...")` in each. Do not keep both copies in one namespace: the classes would clash.
