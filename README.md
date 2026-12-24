# Shader Graph Custom Master Node (SubTarget) – Guide & Skills

**English** | [한국어](./README.ko.md) | [日本語](./README.ja.md) | [简体中文](./README.zh-CN.md)

[![Made with Unity](https://img.shields.io/badge/Made%20with-Unity-57b9d3.svg?style=flat&logo=unity)](https://unity3d.com)
![Unity](https://img.shields.io/badge/Unity-6000.7+-222c37?style=flat)
![Pipeline](https://img.shields.io/badge/pipeline-URP%2017.7-5CB5CC?style=flat)
![License](https://img.shields.io/github/license/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills)
![Version](https://img.shields.io/github/v/release/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills)

Learn **how to add your own master nodes to URP Shader Graph**, from working samples or by asking an AI agent that has the skill.

[Install](#install) · [Your first graph](#your-first-graph) · [Working with the skill](#working-with-the-skill) · [Samples](#samples) · [Build your own](#build-your-own) · [Good to know](#good-to-know)

![Example scene: the same model and light, only the master node differs](./docs/images/showcase.png)

## Install

The **skill** teaches your AI agent to build master nodes. The **package** holds the samples and base classes that it builds on. Install both to work with an agent, or only the package to read and use the samples yourself.

### 1. Skill for AI agents

Type this in Claude Code:

```text
/plugin install shadergraph-master-node --marketplace jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills
```

If you open this repository itself in Claude Code, the skill is already there.

<details>
<summary>Older Claude Code, manual copy, Codex</summary>

**Claude Code older than 2.1.275**

```text
/plugin marketplace add jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills
/plugin install shadergraph-master-node@clrain-shadergraph
```

**Copy the folder <code>.claude/skills/shadergraph-master-node</code> yourself**

| Use it in | Location |
|---|---|
| One project, shared with the team | `<project>/.claude/skills/shadergraph-master-node` |
| All my projects | `~/.claude/skills/shadergraph-master-node` |

**Codex** – copy the same folder to `<project>/.agents/skills/` or `~/.agents/skills/`.

</details>

### 2. Unity package

Open **Window > Package Management > Package Manager**, choose **+ > Install package from git URL** and paste:

```text
https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills.git?path=/Packages/com.clrain.shadergraph-masternodes
```

**Requires** Unity 6000.7 or newer with URP and Shader Graph 17.7 or newer. For older editors, use a [1.x release](https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills/releases).

> [!WARNING]
> Coming from 1.x? **Remove `com.clrain.customshadergraph` first.** With both installed, the same classes are defined twice and the URP editor code does not compile. Graphs made with 1.x open with their settings.

<details>
<summary>Fixed version, manifest.json, folder copy, example project</summary>

**Fixed version** – add `#tag` or `#commit` to the end of the URL.

**manifest.json** – add this line to `dependencies` in `Packages/manifest.json`:

```json
"com.clrain.shadergraph-masternodes": "https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills.git?path=/Packages/com.clrain.shadergraph-masternodes"
```

**Folder copy** – to edit the samples, copy `Packages/com.clrain.shadergraph-masternodes` into the `Packages` folder of your project.

**Example project** – clone this repository and open it in Unity to get the example scenes and graphs. They are not part of the package.

</details>

## What is inside

A master node here is an entry of the **Material** list in the Graph Inspector, such as Lit or Unlit. In code it is a `SubTarget` class, which decides the passes, keywords and master stack blocks of the shader.

The samples do not copy URP code. They wrap a stock master node and change only what they need, so new features and fixes of URP come along when you update it.

- **Samples**: 8 master nodes and 11 nodes. Each sample shows one technique.
- **Skill**: ask Claude Code or Codex for "a master node with an outline", and it picks the right sample and builds yours from it.
- **2D too**: one sample gives sprites the 3D main light and its shadows. See [2D sprites](#2d-sprites).
- **Rendering paths**: tests check that the 3D samples look the same in Forward, Forward+, Deferred and Deferred+.

## Your first graph

1. In the Project window, choose one of **Create > Shader Graph > URP > CustomMasterNode - ...**
2. For a graph that you already have, change **Graph Inspector > Graph Settings > Universal > Material**.
3. Save the graph and assign it to a material.

Everything that this package adds starts with `CustomMasterNode - `, so you can tell it from URP's own entries.

![Lit + Custom Blocks graph with three added Shade blocks in the master stack](./docs/images/graph-custom-blocks.png)

*Lit + Custom Blocks. The graph feeds the three added Shade blocks to draw a halftone shadow.*

## Working with the skill

[`shadergraph-master-node`](./.claude/skills/shadergraph-master-node/SKILL.md) has a table for choosing a sample, an explanation of each technique, starter code that compiles as it is, and a list of checks with the cause of common symptoms. It refers to the sample code, so **install the Unity package as well**.

Just ask. The skill turns on by itself:

```text
Make a master node based on Lit with a block that controls wetness
```
```text
My Unlit graph gets no shadows. Turn it into a master node with the light keywords
```
```text
My master node is gray, but only in Deferred. Find out why
```

To call it directly, type `/shadergraph-master-node`, or `/shadergraph-master-node:shadergraph-master-node` if you installed the plugin.

## Samples

All of them are in `Assets/Examples/Example Scene.unity`. Model, light and base color are the same. Only the master node differs.

| | Sample | What it shows |
|---|---|---|
| <img src="./docs/images/sample-lit-keywords.png" width="200" alt="Lit + Keywords"> | **Lit + Keywords**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitKeywords) | The smallest example of wrapping the stock Lit. Adds `multi_compile` keywords from the master node. Looks the same as the stock Lit. |
| <img src="./docs/images/sample-lit-custom-passes.png" width="200" alt="Lit + Custom Passes"> | **Lit + Custom Passes**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomPasses) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitCustomPasses) | Replaces the fragment function of the Forward, GBuffer and 2D passes with its own. Adds a rim light as an example. |
| <img src="./docs/images/sample-lit-toon-lighting.png" width="200" alt="Lit + Toon Lighting"> | **Lit + Toon Lighting**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitToon) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitToon) | Keeps URP's fragment function and changes only the lighting. Also adds settings to the Graph Inspector. |
| <img src="./docs/images/sample-lit-custom-blocks.png" width="200" alt="Lit + Custom Blocks"> | **Lit + Custom Blocks**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomBlocks) | Adds new blocks to the master stack and reads them in HLSL. |
| <img src="./docs/images/sample-lit-outline-pass.png" width="200" alt="Lit + Outline Pass"> | **Lit + Outline Pass**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitOutline) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitOutline) | Adds one more pass, with material properties and its own inspector. |
| <img src="./docs/images/sample-unlit-lights.png" width="200" alt="Unlit + Lights"> | **Unlit + Lights**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/UnlitLightsPass.hlsl) | Adds the light keywords to Unlit, so that the graph can compute light and shadow itself. |
| <img src="./docs/images/sample-unlit-custom-template.png" width="200" alt="Unlit + Custom Template"> | **Unlit + Custom Template**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitTemplate) | Replaces the `.template` from which Shader Graph builds the pass. Runs the graph several times per pixel and averages the result. |
| <img src="./docs/images/sample-sprite-main-light.png" width="200" alt="Sprite + Main Light"> | **Sprite + Main Light**<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/SpriteMainLight) | A 2D sprite that receives 3D light and shadow, and casts a shadow. |
| <img src="./docs/images/sample-keyword-switch.png" width="200" alt="Keyword Switch"> | **Keyword Switch** (node)<br>[Code](./Packages/com.clrain.shadergraph-masternodes/Editor/Nodes/KeywordSwitchNode.cs) | Declares a `multi_compile` keyword from an ordinary node instead of the master node. Works in the stock master nodes too. |

### 2D sprites

![Left: URP's sprite. Right: Sprite + Main Light with 3D light and shadow](./docs/images/showcase-2d.png)

This is `Assets/Examples/Example Scene 2D.unity`. Both frames use the same sprites in the same places. Only the material differs. In the bottom row, the shadow moves away as the sprite moves away from the wall.

To use it in your own scene:

1. Set the **Renderer** of the camera to a Universal Renderer. The 2D Renderer has no main light.
2. Turn on **Cast Shadows** for the sprite. It is off for new sprites. Switch the Inspector to Debug mode to find it, or set `spriteRenderer.shadowCastingMode = ShadowCastingMode.On` in a script.
3. Give the sprites different **Z positions**. The gap between them is what moves the shadow.

### Light keywords and light nodes

URP's HLSL keeps its light features behind `#if`. Without the keyword, the code for shadows or additional lights is not compiled, and a node only returns its default value. **Unlit + Lights** adds the keywords it needs from the master node. See [`s_LightKeywords`](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights/UnlitLightsSubTarget.cs) for the list and what each one does.

Compute the light with the nodes under **Create Node > Input > Lighting**.

![Unlit + Lights graph that computes the main light, additional lights, baked GI and SSAO with light nodes](./docs/images/graph-unlit-lights.png)

| Node | What it gives |
|---|---|
| Main Light, Main Light Direct | Direction, color, attenuation and shadow of the main light |
| Additional Lights | The sum of all additional lights. Recommended for Forward+ |
| Additional Light | One additional light, chosen by its index |
| Shadow Coord, Shadow Mask | Shadow coordinates and baked shadows |
| Matching Light Layer | Passes a color only if the light layers match |
| Mix Realtime And BakedGI, Ambient SampleSH | Baked and ambient light |
| Ambient Occlusion | SSAO |

### A keyword from a node

![Keyword Switch node: green when the keyword is on, red when it is off](./docs/images/graph-keyword-switch.png)

### Replacing the template

Left: the stock Unlit. Right: the sample with its own template. Zoom in to see that the edges of the pattern are smoother.

![Rough edges on the left, smooth edges on the right](./docs/images/supersampling-off-on.png)

## Build your own

You can start from the [starter](./.claude/skills/shadergraph-master-node/assets/starter) without the skill, too. Copy its `Editor` and `ShaderLibrary` folders to `Assets/MyMasterNodes`, and you get a master node called `My Lit`.

The key is one method, `Modify`. It receives the passes of the stock Lit, and you change only what you need.

```csharp
sealed class MyLitSubTarget : WrapperSubTarget<UniversalLitSubTarget>
{
    protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader) => subShader.EditPasses(pass =>
    {
        if (pass.lightMode is not ("UniversalForward" or "UniversalForwardOnly"))
            return pass;

        pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", "Assets/MyMasterNodes/ShaderLibrary/MyForwardPass.hlsl");
        pass.defines = pass.defines.With("MY_LIT_TINT");
        return pass;
    });
}
```

The reference pages of the skill explain each technique, and they are written for people too:

- [Keywords](./.claude/skills/shadergraph-master-node/references/keywords.md)
- [Passes and HLSL](./.claude/skills/shadergraph-master-node/references/passes.md)
- [Blocks and settings](./.claude/skills/shadergraph-master-node/references/blocks-and-settings.md)
- [Templates](./.claude/skills/shadergraph-master-node/references/templates.md)
- [Checks and troubleshooting](./.claude/skills/shadergraph-master-node/references/checking.md)

## Repository layout

| Location | Content |
|---|---|
| [`Packages/com.clrain.shadergraph-masternodes`](./Packages/com.clrain.shadergraph-masternodes) | The package that gets installed: master nodes, nodes and HLSL |
| [`Assets/Examples`](./Assets/Examples) | Example scenes, graphs and materials |
| [`Assets/Tests`](./Assets/Tests) | Tests for compilation, rendering paths and package structure |
| [`.claude/skills`](./.claude/skills) | The skill for AI agents |
| [`docs/images`](./docs/images) | Images of the READMEs |

## Good to know

- **A compile error reaches far.** The base classes of master nodes are internal, so this code is compiled into URP's editor assembly. An error here stops all of URP's editor code.
- **Light that you compute yourself does not go into the GBuffer**, because Deferred would compute the light again and overwrite it. In Deferred, these samples are drawn with a Forward pass.
- **`multi_compile` adds shader variants.** Remove the keywords that you do not use from the list.
- **Sprite + Main Light needs the Universal Renderer.** The 2D Renderer has no main light.
- **Tested with** Unity 6000.7.1f1 in the Windows editor with Direct3D. Player builds, Vulkan, Metal, OpenGL ES and VFX Graph have not been tested yet.

## Goes well with

- [URP Shader Graph Custom Lighting](https://github.com/Cyanilux/URP_ShaderGraphCustomLighting): a collection of Sub Graphs for custom lighting

## License

[MIT](./LICENSE)
