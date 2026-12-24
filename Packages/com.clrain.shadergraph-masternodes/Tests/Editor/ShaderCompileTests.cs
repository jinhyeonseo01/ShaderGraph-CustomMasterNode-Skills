using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

namespace Clrain.ShaderGraphMasterNodes.Tests
{
    /// <summary>Compiles every pass of every example graph with the keyword sets URP combines at run time.</summary>
    public class ShaderCompileTests
    {
        static readonly Dictionary<string, string[]> s_KeywordSets = new()
        {
            { "none", new string[0] },
            { "shadows, additional lights, SSAO", new[] { "_MAIN_LIGHT_SHADOWS_CASCADE", "_ADDITIONAL_LIGHTS", "_ADDITIONAL_LIGHT_SHADOWS", "_SHADOWS_SOFT", "_SCREEN_SPACE_OCCLUSION" } },
            { "Forward+, screen space shadows", new[] { "_MAIN_LIGHT_SHADOWS_SCREEN", "_CLUSTER_LIGHT_LOOP", "_ADDITIONAL_LIGHT_SHADOWS", "_LIGHT_LAYERS", "_LIGHT_COOKIES" } },
            { "lightmap, shadowmask", new[] { "LIGHTMAP_ON", "DIRLIGHTMAP_COMBINED", "SHADOWS_SHADOWMASK", "LIGHTMAP_SHADOW_MIXING", "_MAIN_LIGHT_SHADOWS" } },
            { "adaptive probe volumes", new[] { "PROBE_VOLUMES_L1", "_MAIN_LIGHT_SHADOWS" } },
            { "decals, rendering layers", new[] { "_DBUFFER_MRT3", "_WRITE_RENDERING_LAYERS", "_GBUFFER_NORMALS_OCT" } },
            { "fog, debug display", new[] { "FOG_LINEAR", "DEBUG_DISPLAY" } },
            { "transparent, alpha clip", new[] { "_SURFACE_TYPE_TRANSPARENT", "_ALPHATEST_ON" } },
            { "2D lights", new[] { "USE_SHAPE_LIGHT_TYPE_0", "USE_SHAPE_LIGHT_TYPE_1", "DEBUG_DISPLAY" } },
        };

        static IEnumerable<string> Graphs() => AssetDatabase.FindAssets("t:Shader", new[] { "Assets/Examples" })
            .Select(AssetDatabase.GUIDToAssetPath).Where(p => p.EndsWith(".shadergraph")).DefaultIfEmpty("(no example graphs)");

        [TestCaseSource(nameof(Graphs))]
        public void EveryPassCompiles(string path)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (shader == null) Assert.Ignore("Example graphs are only part of the repository, not of the package.");

            var errors = new StringBuilder();
            var data = ShaderUtil.GetShaderData(shader);
            for (int s = 0; s < data.SubshaderCount; s++)
            for (int p = 0; p < data.GetSubshader(s).PassCount; p++)
            {
                var pass = data.GetSubshader(s).GetPass(p);
                foreach (var set in s_KeywordSets)
                foreach (var stage in new[] { ShaderType.Vertex, ShaderType.Fragment })
                {
                    var result = pass.CompileVariant(stage, set.Value, ShaderCompilerPlatform.D3D, BuildTarget.StandaloneWindows64);
                    if (result.Success) continue;
                    var messages = result.Messages.Where(m => m.severity == ShaderCompilerMessageSeverity.Error).Select(m => $"{m.file}:{m.line} {m.message}").Distinct();
                    errors.AppendLine($"[{pass.Name} / {stage} / {set.Key}] {string.Join(" | ", messages)}");
                }
            }
            Assert.IsEmpty(errors.ToString());
        }
    }
}
