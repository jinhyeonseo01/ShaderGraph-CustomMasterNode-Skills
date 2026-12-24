# Shader Graph Custom Master Node (SubTarget) – Guide & Skills

Examples that show how to add your own master nodes to URP Shader Graph. In code, a master node is a `SubTarget` class.
Installation, images and the AI agent skill are in the [repository](https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills)
([한국어](https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills/blob/main/README.ko.md),
[日本語](https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills/blob/main/README.ja.md),
[简体中文](https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills/blob/main/README.zh-CN.md)).

**Create a graph:** Assets > Create > Shader Graph > URP. The master nodes, menu items and light nodes of this package all start with `CustomMasterNode - `.

| Master node | What it shows | Look here first |
|---|---|---|
| Lit + Keywords | Wrapping the stock Lit, adding `multi_compile` keywords from the master node | `LitKeywordsSubTarget.cs` |
| Lit + Custom Passes | Its own HLSL for each pass | `LitCustomPassesSubTarget.cs`, `ShaderLibrary/LitCustomPasses` |
| Lit + Toon Lighting | Keeps URP's fragment function and changes only the lighting, adds settings to the Graph Inspector | `ShaderLibrary/LitToon` |
| Lit + Custom Blocks | New blocks in the master stack | `ToonBlockFields.cs` |
| Lit + Outline Pass | One more pass, material properties and its own inspector | `LitOutlineSubTarget.cs` |
| Unlit + Lights | Light keywords in Unlit, removing and changing passes. The graph computes the light | `UnlitLightsSubTarget.cs` |
| Unlit + Custom Template | Its own `.template` for the pass, with its own `$splice` | `UnlitTemplate/Templates` |
| Sprite + Main Light | 3D main light and shadow for 2D sprites. Needs the Universal Renderer, and Cast Shadows turned on for the sprite | `SpriteMainLightSubTarget.cs` |

The **Keyword Switch** node declares a `multi_compile` keyword from an ordinary node. It works in URP's stock master nodes too.

## Good to know

- Without light keywords, an Unlit shader gets no shadows and no additional lights. `s_LightKeywords` in Unlit + Lights is the list that it adds. The stock Unlit of URP 17.7 has a similar option, `Keep Lighting Variants`.
- Unlit + Lights, Toon and Custom Blocks have no GBuffer pass. In the GBuffer, URP would compute the light again and replace yours. In Deferred, they are drawn with a Forward pass after the lighting.
- The outline pass is not part of the depth prepass, and it is not added to transparent materials.
- The custom template started as a copy of URP's template. After an update of URP, the `OwnTemplateHasTheCommandsOfUrp` test in the repository reports the commands that are missing.
- `Editor/MasterNodes.asmref` compiles this code into URP's editor assembly, because the base classes of master nodes are internal. A compile error here stops all of URP's editor code.

| Folder | Content |
|---|---|
| `Editor/Core` | Base classes and tools for wrapping a stock master node |
| `Editor/MasterNodes` | The master nodes, one folder each |
| `Editor/Nodes` | Light nodes and Keyword Switch |
| `ShaderLibrary` | HLSL of the master nodes and nodes |
