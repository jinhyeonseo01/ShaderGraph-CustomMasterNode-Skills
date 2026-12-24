# Shader Graph Custom Master Node (SubTarget) – Guide & Skills

[English](./README.md) | [한국어](./README.ko.md) | [日本語](./README.ja.md) | **简体中文**

[![Made with Unity](https://img.shields.io/badge/Made%20with-Unity-57b9d3.svg?style=flat&logo=unity)](https://unity3d.com)
![Unity](https://img.shields.io/badge/Unity-6000.7+-222c37?style=flat)
![Pipeline](https://img.shields.io/badge/pipeline-URP%2017.7-5CB5CC?style=flat)
![License](https://img.shields.io/github/license/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills)
![Version](https://img.shields.io/github/v/release/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills)

本项目介绍**如何为 URP Shader Graph 添加自己的主节点（Master Node）**。你可以通过可运行的示例学习，也可以让安装了 Skill 的 AI 代理替你制作。

[安装](#安装) · [第一个图](#第一个图) · [使用 Skill](#使用-skill) · [示例](#示例) · [自己动手制作](#自己动手制作) · [注意事项](#注意事项)

![示例场景：模型和灯光相同，只有主节点不同](./docs/images/showcase.png)

## 安装

**Skill** 教 AI 代理如何制作主节点，**包**则包含它所依赖的示例和基类。想和 AI 一起制作，请两个都安装；只想自己阅读和使用示例，安装包即可。

### 1. AI 代理用的 Skill

在 Claude Code 中输入：

```text
/plugin install shadergraph-master-node --marketplace jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills
```

如果直接用 Claude Code 打开本仓库，则无需安装，Skill 会被自动识别。

<details>
<summary>旧版 Claude Code、手动复制、Codex</summary>

**低于 2.1.275 的 Claude Code**

```text
/plugin marketplace add jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills
/plugin install shadergraph-master-node@clrain-shadergraph
```

**手动复制 <code>.claude/skills/shadergraph-master-node</code> 文件夹**

| 使用范围 | 位置 |
|---|---|
| 单个项目（与团队共享） | `<项目>/.claude/skills/shadergraph-master-node` |
| 我的所有项目 | `~/.claude/skills/shadergraph-master-node` |

**Codex** – 将同一个文件夹复制到 `<项目>/.agents/skills/` 或 `~/.agents/skills/`。

</details>

### 2. Unity 包

打开 **Window > Package Management > Package Manager**，选择 **+ > Install package from git URL**，然后粘贴以下地址：

```text
https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills.git?path=/Packages/com.clrain.shadergraph-masternodes
```

**版本要求**：Unity 6000.7 或更高版本，URP 和 Shader Graph 17.7 或更高版本。更旧的编辑器请使用 [1.x 版本](https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills/releases)。

> [!WARNING]
> 如果你使用过 1.x，请**先删除 `com.clrain.customshadergraph`**。两者同时存在时，相同的类会被定义两次，导致 URP 编辑器代码无法编译。用 1.x 制作的图可以正常打开，并保留原有设置。

<details>
<summary>固定版本、manifest.json、复制文件夹、示例工程</summary>

**固定版本** – 在地址末尾加上 `#标签` 或 `#提交`。

**manifest.json** – 在 `Packages/manifest.json` 的 `dependencies` 中加入这一行：

```json
"com.clrain.shadergraph-masternodes": "https://github.com/jinhyeonseo01/ShaderGraph-CustomMasterNode-Skills.git?path=/Packages/com.clrain.shadergraph-masternodes"
```

**复制文件夹** – 如果想直接修改示例代码，请将 `Packages/com.clrain.shadergraph-masternodes` 文件夹复制到你项目的 `Packages` 文件夹中。

**示例工程** – 克隆本仓库并用 Unity 打开，即可查看示例场景和图。它们不包含在包中。

</details>

## 项目内容

这里的主节点是指 Graph Inspector 的 **Material** 中可选的 Lit、Unlit 等选项。在代码中它是一个 `SubTarget` 类，决定着色器的 Pass、关键字和主堆栈（Master Stack）中的块。

示例没有复制 URP 的代码，而是包装原有的主节点，只修改需要的部分。因此更新 URP 时，新功能和修复也会一并生效。

- **示例**：8 个主节点和 11 个节点。每个示例讲解一种技术。
- **Skill**：对 Claude Code 或 Codex 说“做一个带描边的主节点”，它就会选择合适的示例，并在你的项目中制作出来。
- **也支持 2D**：有一个示例可以让精灵接收 3D 主光源的光照和阴影。请看 [2D 精灵](#2d-精灵)。
- **渲染路径**：通过测试确认 3D 示例在 Forward、Forward+、Deferred 和 Deferred+ 下的效果一致。

## 第一个图

1. 在 Project 窗口中选择 **Create > Shader Graph > URP > CustomMasterNode - ...** 中的任意一项。
2. 对于已有的图，在 **Graph Inspector > Graph Settings > Universal > Material** 中切换。
3. 保存并指定给材质。

本包添加的所有条目名称都以 `CustomMasterNode - ` 开头，便于与 URP 自带的条目区分。

![Lit + Custom Blocks 的图，主堆栈中多了三个 Shade 块](./docs/images/graph-custom-blocks.png)

*Lit + Custom Blocks。图连接到新增的三个 Shade 块，绘制出网点阴影。*

## 使用 Skill

[`shadergraph-master-node`](./.claude/skills/shadergraph-master-node/SKILL.md) 包含用于挑选示例的表格、各项技术的说明、可直接编译的起始代码，以及检查步骤和常见症状的原因。它会参考示例代码，因此**请同时安装 Unity 包**。

像平常一样提出需求即可，Skill 会自动启用：

```text
基于 Lit 做一个主节点，带有控制潮湿程度的块
```
```text
我的 Unlit 图接收不到阴影，把它改成带光照关键字的主节点
```
```text
我的主节点只在 Deferred 下变成灰色，帮我找出原因
```

如需直接调用，请输入 `/shadergraph-master-node`。如果以插件方式安装，则输入 `/shadergraph-master-node:shadergraph-master-node`。

## 示例

全部位于 `Assets/Examples/Example Scene.unity`。模型、灯光和基础颜色都相同，只有主节点不同。

| | 示例 | 展示的内容 |
|---|---|---|
| <img src="./docs/images/sample-lit-keywords.png" width="200" alt="Lit + Keywords"> | **Lit + Keywords**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitKeywords) | 包装原有 Lit 的最小示例。从主节点添加 `multi_compile` 关键字，画面与原有 Lit 相同。 |
| <img src="./docs/images/sample-lit-custom-passes.png" width="200" alt="Lit + Custom Passes"> | **Lit + Custom Passes**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomPasses) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitCustomPasses) | 将 Forward、GBuffer 和 2D Pass 的片元函数分别替换为自己的函数，并以边缘光为例。 |
| <img src="./docs/images/sample-lit-toon-lighting.png" width="200" alt="Lit + Toon Lighting"> | **Lit + Toon Lighting**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitToon) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitToon) | 保留 URP 的片元函数，只修改光照计算，并在 Graph Inspector 中添加设置。 |
| <img src="./docs/images/sample-lit-custom-blocks.png" width="200" alt="Lit + Custom Blocks"> | **Lit + Custom Blocks**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitCustomBlocks) | 在主堆栈中添加新的块，并在 HLSL 中读取。 |
| <img src="./docs/images/sample-lit-outline-pass.png" width="200" alt="Lit + Outline Pass"> | **Lit + Outline Pass**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/LitOutline) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/LitOutline) | 额外添加一个 Pass，以及材质属性和专用的检视面板。 |
| <img src="./docs/images/sample-unlit-lights.png" width="200" alt="Unlit + Lights"> | **Unlit + Lights**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights) · [HLSL](./Packages/com.clrain.shadergraph-masternodes/ShaderLibrary/UnlitLightsPass.hlsl) | 为 Unlit 添加光照关键字，从而可以在图中自行计算光照和阴影。 |
| <img src="./docs/images/sample-unlit-custom-template.png" width="200" alt="Unlit + Custom Template"> | **Unlit + Custom Template**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitTemplate) | 替换 Shader Graph 用来生成 Pass 的 `.template`。每个像素多次执行图并取平均值。 |
| <img src="./docs/images/sample-sprite-main-light.png" width="200" alt="Sprite + Main Light"> | **Sprite + Main Light**<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/SpriteMainLight) | 2D 精灵可以接收 3D 光照和阴影，也能投射阴影。 |
| <img src="./docs/images/sample-keyword-switch.png" width="200" alt="Keyword Switch"> | **Keyword Switch** (节点)<br>[代码](./Packages/com.clrain.shadergraph-masternodes/Editor/Nodes/KeywordSwitchNode.cs) | 不通过主节点，而是在普通节点中声明 `multi_compile`。在 URP 自带的主节点中也能使用。 |

### 2D 精灵

![左侧为 URP 自带的精灵，右侧为接收 3D 光照和阴影的 Sprite + Main Light](./docs/images/showcase-2d.png)

这是 `Assets/Examples/Example Scene 2D.unity`。两个画框中的精灵和摆放位置完全相同，只有材质不同。下面一排展示了精灵离墙越远，阴影也离得越远。

在自己的场景中使用时，请设置以下三项：

1. 将相机的 **Renderer** 设为 Universal Renderer。2D Renderer 没有主光源。
2. 开启精灵的 **Cast Shadows**。新建的精灵默认关闭。将 Inspector 切换到 Debug 模式即可看到，也可以在脚本中设置 `spriteRenderer.shadowCastingMode = ShadowCastingMode.On`。
3. 为各个精灵设置不同的 **Z 位置**。前后间距决定阴影偏移的距离。

### 光照关键字与光照节点

URP 的 HLSL 用 `#if` 区分各项光照功能。缺少关键字时，阴影或附加光源的代码不会被编译，节点只会返回默认值。**Unlit + Lights** 会从主节点添加所需的关键字。列表和说明见 [`s_LightKeywords`](./Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitLights/UnlitLightsSubTarget.cs)。

请使用 **Create Node > Input > Lighting** 下的节点计算光照。

![Unlit + Lights 的图，用光照节点计算主光源、附加光源、Baked GI 和 SSAO](./docs/images/graph-unlit-lights.png)

| 节点 | 作用 |
|---|---|
| Main Light, Main Light Direct | 主光源的方向、颜色、衰减和阴影 |
| Additional Lights | 所有附加光源的总和。在 Forward+ 中推荐使用此节点 |
| Additional Light | 按编号选择的单个附加光源 |
| Shadow Coord, Shadow Mask | 阴影坐标和烘焙阴影 |
| Matching Light Layer | 仅当光照层匹配时才让颜色通过 |
| Mix Realtime And BakedGI, Ambient SampleSH | 烘焙光照和环境光 |
| Ambient Occlusion | SSAO |

### 从节点添加关键字

![Keyword Switch 节点：关键字开启时输出绿色，关闭时输出红色](./docs/images/graph-keyword-switch.png)

### 替换模板

左侧为原有的 Unlit，右侧为替换了模板的示例。放大后可以看到图案边缘的锯齿变得平滑。

![左侧边缘粗糙，右侧边缘平滑](./docs/images/supersampling-off-on.png)

## 自己动手制作

不使用 Skill 时，也可以从[起始代码](./.claude/skills/shadergraph-master-node/assets/starter)开始。将其中的 `Editor` 和 `ShaderLibrary` 复制到 `Assets/MyMasterNodes`，就会得到一个名为 `My Lit` 的主节点。

关键只有 `Modify` 这一个方法。它接收原有 Lit 生成的 Pass 列表，你只需修改需要的部分。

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

各项技术的说明在 Skill 的参考文档中，同样适合直接阅读（英文）：

- [关键字](./.claude/skills/shadergraph-master-node/references/keywords.md)
- [Pass 与 HLSL](./.claude/skills/shadergraph-master-node/references/passes.md)
- [块与设置](./.claude/skills/shadergraph-master-node/references/blocks-and-settings.md)
- [模板](./.claude/skills/shadergraph-master-node/references/templates.md)
- [检查与故障排除](./.claude/skills/shadergraph-master-node/references/checking.md)

## 仓库结构

| 位置 | 内容 |
|---|---|
| [`Packages/com.clrain.shadergraph-masternodes`](./Packages/com.clrain.shadergraph-masternodes) | 实际安装的包：主节点、节点和 HLSL |
| [`Assets/Examples`](./Assets/Examples) | 示例场景、图和材质 |
| [`Assets/Tests`](./Assets/Tests) | 编译、渲染路径和包结构的测试 |
| [`.claude/skills`](./.claude/skills) | AI 代理用的 Skill |
| [`docs/images`](./docs/images) | README 使用的图片 |

## 注意事项

- **编译错误的影响范围很大。** 主节点的基类是 internal，因此这些代码会编译进 URP 的编辑器程序集。这里一旦出错，URP 的全部编辑器代码都会停止工作。
- **自行计算的光照不会写入 GBuffer**，因为 Deferred 会重新计算光照并将其覆盖。在 Deferred 中，这些示例使用 Forward Pass 绘制。
- **`multi_compile` 会增加着色器变体。** 请从列表中删除不使用的关键字。
- **Sprite + Main Light 仅适用于 Universal Renderer。** 2D Renderer 没有主光源。
- **已测试的环境**：Unity 6000.7.1f1，Windows 编辑器，Direct3D。玩家构建、Vulkan、Metal、OpenGL ES 以及 VFX Graph 尚未测试。

## 推荐搭配的库

- [URP Shader Graph Custom Lighting](https://github.com/Cyanilux/URP_ShaderGraphCustomLighting): 用于自定义光照的 Sub Graph 合集

## 许可证

[MIT](./LICENSE)
