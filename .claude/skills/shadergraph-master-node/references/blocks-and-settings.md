# Blocks and settings

| Who decides, and when | Use |
|---|---|
| The graph, per pixel or vertex | a block |
| The author of the graph, once | a setting in the Graph Inspector, which becomes a define |
| Each material | a Blackboard property, or `CollectShaderProperties` ([passes.md](passes.md)) |

## Add a block to the master stack

Sample: `Editor/MasterNodes/LitCustomBlocks/`. Declare it (`ToonBlockFields.cs`):

```csharp
static class MyBlockFields
{
    [GenerateBlocks("My Blocks")]
    public struct SurfaceDescription
    {
        public static string name = "SurfaceDescription"; // has to be this name
        public static BlockFieldDescriptor Wetness = new(name, "Wetness", "Wetness", "SURFACEDESCRIPTION_WETNESS",
            new FloatControl(0f), ShaderStage.Fragment);
    }
}
```

`GenerateBlocks` makes Shader Graph find it. Then all three of these, or it does not work:

1. `GetActiveBlocks`: call base, then `context.AddBlock(MyBlockFields.SurfaceDescription.Wetness)`. Missing: the block is gray.
2. `pass.validPixelBlocks = pass.validPixelBlocks.Concat(s_Blocks).ToArray()` in each pass that reads it. Missing: the HLSL
   does not compile, because `SurfaceDescription` has no such field.
3. A define, so that HLSL shared with other master nodes knows the field is there: `pass.defines.With("MY_BLOCKS")`.

HLSL reads `surfaceDescription.Wetness`, the **second** argument. Saved graphs store that name too, so do not change it later.
`SurfaceData` of URP has no room for new values. Pass them to the lighting through a `static` variable, as
`ShaderLibrary/LitToon/ForwardPass.hlsl` does with `s_Toon`.

Block names must be unique in the project. Prefix them if they could clash.

## Remove blocks

Override `GetActiveBlocks` without calling base and add only what is needed. See `UnlitLightsSubTarget.cs`.

## Add a setting

Sample: `LitToonSubTarget.cs` (enum), `LitCustomPassesSubTarget.cs` (toggle), `LitKeywordsSubTarget.cs` (text).

```csharp
[SerializeField] bool m_Wet = true; // saved in the graph file

public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
{
    base.GetPropertiesGUI(ref context, onChange, registerUndo);
    context.AddProperty("Wet", "Tooltip", 0, new Toggle { value = m_Wet }, evt =>
    {
        if (Equals(m_Wet, evt.newValue)) return;
        registerUndo("Change Wet"); // before the change, or undo restores the new value
        m_Wet = evt.newValue;
        onChange();                 // rebuilds the shader
    });
}
```

In `Modify`: `if (m_Wet) pass.defines = pass.defines.With("MY_WET");`

Settings of the wrapped master node are stored in `inner`, for example `inner.normalDropOffSpace`. Surface type, alpha clip and
the like belong to `target`.
