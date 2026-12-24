---
name: shadergraph-master-node
description: Build, change or debug a custom Shader Graph master node (SubTarget) for Unity URP 17.7 / Unity 6000.7, starting from the CustomMasterNode samples. Use it to add multi_compile keywords from a master node or a node, replace the HLSL of a pass (fragment function, lighting model), add blocks to the master stack, add a pass such as an outline, add settings to the Graph Inspector, swap the .template Shader Graph builds a pass from, or make lights and shadows work in an Unlit or Sprite graph, also in Forward+ and Deferred. Korean triggers - 커스텀 마스터 노드, 마스터 노드 추가, 셰이더 그래프 키워드 주입, 커스텀 패스, 툰 셰이딩, 외곽선 패스, 빌드 템플릿.
license: See LICENSE in the repository
compatibility: Unity 6000.7 or newer with URP and Shader Graph 17.7. Needs the package com.clrain.shadergraph-masternodes, or a copy of its Editor/Core folder.
---

# Custom master nodes for URP Shader Graph

A master node is a C# class, a `SubTarget`. It describes the SubShader (passes, keywords, includes, blocks), and Shader
Graph writes the shader from that description. The way used here: **wrap a master node of URP and edit its description.**
Never copy URP's `UniversalLitSubTarget.cs`. A copy stops receiving URP's fixes and passes.

## 1. Find the sources

The samples are the reference. Read the one that matches before writing code. The package is in one of:

- `Packages/com.clrain.shadergraph-masternodes/` (this repository, or an embedded copy)
- `Library/PackageCache/com.clrain.shadergraph-masternodes@<hash>/` (installed by git URL; read only)

URP and Shader Graph are in `Library/PackageCache/com.unity.render-pipelines.universal@<hash>/Editor/ShaderGraph/` and
`Library/PackageCache/com.unity.shadergraph@<hash>/Editor/`. Check names there instead of guessing; they are internal and
change between versions.

If the package is missing, ask the user whether to install it (see the README) before doing it.

## 2. Pick the smallest technique

Go down the list and stop at the first row that is enough.

| The user wants | Technique | Sample (in `Editor/MasterNodes/` unless noted) | Read |
|---|---|---|---|
| Arithmetic on colors, UVs, light values | No master node. Nodes or a Custom Function node | `Editor/Nodes/` for light nodes | |
| A keyword that belongs to one node | Declare it in the node | `Editor/Nodes/KeywordSwitchNode.cs` | [keywords](references/keywords.md) |
| A keyword in the whole shader | Add it to the passes | `LitKeywords` | [keywords](references/keywords.md) |
| Lights and shadows in an Unlit graph | Light keywords, forward only | `UnlitLights` | [keywords](references/keywords.md) |
| 3D light on a 2D sprite | Light keywords, shadow pass | `SpriteMainLight` | [keywords](references/keywords.md) |
| Another lighting model | Replace the lighting function only | `LitToon` | [passes](references/passes.md) |
| Change the surface before lighting, or own the fragment | HLSL file per pass | `LitCustomPasses` | [passes](references/passes.md) |
| One more draw of the mesh | Add a pass and its properties | `LitOutline` | [passes](references/passes.md) |
| New inputs in the master stack | Custom blocks | `LitCustomBlocks` | [blocks and settings](references/blocks-and-settings.md) |
| A setting in the Graph Inspector | `GetPropertiesGUI` and a define | `LitToon`, `LitCustomPasses` | [blocks and settings](references/blocks-and-settings.md) |
| Change what is around or between the generated functions | Own `.template` | `UnlitTemplate` | [templates](references/templates.md) |

Techniques combine. `LitCustomBlocks` wraps `LitToon`, which already wraps Lit.

## 3. Choose the base class

- `WrapperSubTarget<TInner>`: the normal choice. `TInner` is any URP SubTarget with a public constructor, such as
  `UniversalLitSubTarget`, `UniversalUnlitSubTarget`, `UniversalSpriteLitSubTarget`, or one of the samples.
- `ForwardOnlyLitSubTarget`: **required when the shader computes its own light.** Deferred relights everything in the
  GBuffer the way Lit does, so own lighting would be lost there. This class removes the GBuffer pass and renames
  the passes to `UniversalForwardOnly` and `DepthNormalsOnly`, which Deferred draws separately.

Changing only the surface (albedo, emission, normal) can stay in the GBuffer. Then change the forward **and** the GBuffer
pass through one shared HLSL function, as `LitCustomPasses/Surface.hlsl` does.

## 4. Create the files

Put the user's code in the user's own folder, not into the package. Copy [assets/starter](assets/starter) there, for example
to `Assets/MyMasterNodes/`:

- `Editor/MyMasterNodes.asmref`: compiles the folder into `Unity.RenderPipelines.Universal.Editor`. The base classes are
  internal, so an `.asmdef` of your own cannot reach them.
- `Editor/MyLitSubTarget.cs` and `ShaderLibrary/MyForwardPass.hlsl`: a master node that runs and changes the surface.

Then, in this order:

1. Rename the class, its file, `displayName`, the menu item and the paths. Use a namespace of your own.
2. Give `MyLitSubTarget.cs` a `.meta` file with a new GUID (32 hex digits) and put the **same** GUID in `kSourceCodeGuid`.
   Without this, graphs are not rebuilt when the class changes. If Unity has already written the `.meta`, use its GUID.
3. Edit `Modify`. Keep one idea per step and let it compile in between.

Rules that prevent the usual damage:

- Wrap every C# file in `#if UNITY_6000_7_OR_NEWER`. **A compile error here stops the whole URP editor**, so compile after
  each change and fix errors at once.
- Never change a collection of a pass in place. Many are static fields shared with stock Lit. The methods in `PassEditing`
  (`With`, `Without`, `Where`, `Replace`) return copies.
- `Replace("File.hlsl", path)` throws when the pass has no such include. That is intended: it reports a renamed file.
- Do not implement `ILegacyTarget`. URP would convert its own old graphs to your master node.
- Saved graphs find the class by its full name. When renaming a released class, add `[FormerName("Old.Full.Name")]`.
- HLSL and template paths start with `Assets/` or `Packages/`.

## 5. Check

Follow [references/checking.md](references/checking.md). At least: no compile errors in the Console, the generated shader contains
the change, and the object looks right in Forward, Forward+ and Deferred. Tell the user which of these you did not check.
