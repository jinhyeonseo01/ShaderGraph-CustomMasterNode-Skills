# Changelog

## [2.0.0-pre.1] - Unreleased

### Changed
- The package is now `com.clrain.shadergraph-masternodes` and lives in `Packages/`. Remove `com.clrain.customshadergraph` first: with both installed, the same classes are defined twice and the URP editor assembly does not compile.
- Requires Unity 6000.7 and URP 17.7. Older editors skip the code; use 1.x there.
- Only `Editor/` is compiled into URP's editor assembly.
- Custom Lit is now **Lit + Keywords** and Custom Unlit is now **Unlit + Lights**. Both wrap URP's Lit instead of copying it. Existing graphs open with their settings.
- Master nodes, menu items and light nodes start with `CustomMasterNode - `.
- The light nodes no longer apply SSAO by themselves. Use the Ambient Occlusion node, or Default SSAO of Unlit + Lights.
- Sprite Custom Lit is now **Sprite + Main Light** and wraps URP's Sprite Lit. Existing graphs open with their settings.
- Additional Light returns black when there are fewer lights than its index.
- Matching Light Layer takes the Layer Match output of the light nodes (0 or 1) instead of a layer mask.

### Added
- `WrapperSubTarget`, `PassEditing` and `MasterNodeMenu` to build master nodes from URP's own.
- Master nodes: **Lit + Custom Passes**, **Lit + Toon Lighting**, **Lit + Custom Blocks**, **Lit + Outline Pass** and **Unlit + Custom Template**.
- Keyword Switch node, which declares a `multi_compile` keyword from a node.
- Extra Keywords in Lit + Keywords: `multi_compile` keywords without a Blackboard keyword.
- Additional Lights node, which adds up every light and works in Forward+.
- Tests for compilation, rendering paths and package structure. They are in the repository, not in the package.

### Fixed
- Unlit + Lights was a flat gray in Deferred and Deferred+.
- Lights out of reach changed the color of Unlit + Lights in Forward+.
- The Direct and Indirect outputs of Ambient Occlusion were swapped. Graphs that worked around this need their wires swapped back.
- Transparent Unlit + Lights was too bright.
- URP's Autodesk Interactive, Arnold and 3ds Max graphs were converted to this package's shader when imported.

### Removed
- Unused copies of URP shader code and material inspectors.
- The `com.unity.feature.2d` dependency.
- The public `ConfigPath` class.
