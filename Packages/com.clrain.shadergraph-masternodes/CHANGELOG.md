# Changelog

## [2.0.0-pre.1] - Unreleased

### Changed
- The package is now `com.clrain.shadergraph-masternodes` and lives in `Packages/`. Remove `com.clrain.customshadergraph` first: with both installed, the same classes are defined twice and the URP editor assembly does not compile.
- Requires Unity 6000.7 and URP 17.7. Older editors skip the code; use 1.x there.
- Only `Editor/` is compiled into URP's editor assembly.

### Removed
- Unused copies of URP shader code and material inspectors.
- The `com.unity.feature.2d` dependency.
- The public `ConfigPath` class.
