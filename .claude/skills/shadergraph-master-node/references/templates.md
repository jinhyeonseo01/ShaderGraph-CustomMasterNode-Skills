# Own templates

Shader Graph fills a text file per pass, `ShaderPass.template`. Change it only for what no include can do: running the graph several times,
code between generated functions, another order. A template cannot be overridden in parts, so it is a copy that must follow URP updates.

Sample: `Editor/MasterNodes/UnlitTemplate/` runs the graph up to 16 times per pixel and averages the result.

## Connect it

```csharp
pass.passTemplatePath = k_Templates + "/MyPass.template";                                        // 1. the pass
pass.sharedTemplateDirectories = pass.sharedTemplateDirectories.Append(k_Templates).ToArray();   // 2. files it includes
pass.additionalCommands = new AdditionalCommandCollection
{
    new AdditionalCommandDescriptor("MyCommand", "text to insert"),                              // 3. $splice(MyCommand)
};
```

Pick the pass by `pass.displayName` or `pass.lightMode`. The others keep URP's template.

## Write it

1. Copy `Editor/ShaderGraph/Templates/ShaderPass.template` of the installed **URP** package. The one in Shader Graph's
   `Targets/BuiltIn` is for the Built-in pipeline.
2. Change it. Keep every `$splice(...)` and `$Struct.field:` line unless you know what it stands for.

| Text | Meaning |
|---|---|
| `$splice(Name)` | Inserts generated text: `GraphPixel`, `PassKeywords`, `PostGraphIncludes`, ... |
| `$Varyings.normalWS: code` | The line stays only if the pass uses this field |
| `$include("File.template.hlsl")` | Inserts another template file. The **last** folder in `sharedTemplateDirectories` wins, so a file with the name of URP's replaces it |

The files are dependencies of the graph, so saving one rebuilds it.

## What has no template

`Shader`, `Properties`, `SubShader` and tags are written by `Generator.cs`. Change them through `SubShaderDescriptor` or the
`TargetSetupContext`. Node thumbnails use Shader Graph's own `PreviewTarget` and cannot be changed without editing that package.

## After a URP update

Compare the commands of both files. Any command missing from yours is a feature that silently stops working. The test
`OwnTemplateHasTheCommandsOfUrp` in `Assets/Tests/Editor/MasterNodeTests.cs` of the repository (not in the package) does this for the sample and can be copied.
