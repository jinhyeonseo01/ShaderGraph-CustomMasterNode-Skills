using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Clrain.ShaderGraphMasterNodes.Tests
{
    /// <summary>Checks the passes and keywords that each master node generates.</summary>
    public class MasterNodeTests
    {
        const string k_TestGraphs = "Packages/com.clrain.shadergraph-masternodes/Tests/Editor/Graphs/";
        const string k_ExampleGraphs = "Assets/Examples/Shaders/";

        static ShaderData.Subshader Load(string path, out Shader shader)
        {
            shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (shader == null && path.StartsWith("Assets/")) Assert.Ignore("Example graphs are only part of the repository, not of the package.");
            Assert.IsNotNull(shader, path);
            return ShaderUtil.GetShaderData(shader).GetSubshader(0);
        }

        static ShaderData.Subshader Load(string path) => Load(path, out _);

        static IEnumerable<ShaderData.Pass> Passes(ShaderData.Subshader subshader) =>
            Enumerable.Range(0, subshader.PassCount).Select(subshader.GetPass);

        static string LightMode(ShaderData.Pass pass) => pass.FindTagValue(new UnityEngine.Rendering.ShaderTagId("LightMode")).name;

        static ShaderData.Pass Find(ShaderData.Subshader subshader, string lightMode) => Passes(subshader).Single(p => LightMode(p) == lightMode);

        [Test]
        public void LitKeywordsHasThePassesOfUrpLit()
        {
            var expected = Passes(Load(k_ExampleGraphs + "Standards/URP Lit Shader.shadergraph")).Select(LightMode);
            var actual = Passes(Load(k_ExampleGraphs + "Custom Lit Shader.shadergraph")).Select(LightMode);
            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void ExtraKeywordsAreInEveryPass()
        {
            var subshader = Load(k_TestGraphs + "Extra Keywords.shadergraph", out var shader);
            foreach (var pass in Passes(subshader))
                Assert.IsTrue(pass.SourceCode.Contains("#pragma multi_compile _ TEST_EXTRA_KEYWORD"), pass.Name);
            Assert.IsTrue(shader.keywordSpace.FindKeyword("TEST_EXTRA_KEYWORD").isValid);
        }

        [TestCase(k_ExampleGraphs + "Custom Unlit Shader.shadergraph")]
        [TestCase(k_TestGraphs + "Version 1 Custom Unlit.shadergraph")]
        public void UnlitLightsIsDrawnAfterDeferredLighting(string path)
        {
            var subshader = Load(path);
            var lightModes = Passes(subshader).Select(LightMode).ToArray();
            CollectionAssert.Contains(lightModes, "UniversalForwardOnly");
            CollectionAssert.Contains(lightModes, "DepthNormalsOnly");
            CollectionAssert.DoesNotContain(lightModes, "UniversalForward");
            CollectionAssert.DoesNotContain(lightModes, "UniversalGBuffer");
            CollectionAssert.DoesNotContain(lightModes, "DepthNormals");
            Assert.AreEqual("Unlit", subshader.FindTagValue(new UnityEngine.Rendering.ShaderTagId("UniversalMaterialType")).name);
        }

        // Saved with a specular workflow, world space normals and clear coat.
        [Test]
        public void SettingsOfVersion1AreKept()
        {
            var code = Find(Load(k_TestGraphs + "Version 1 Custom Lit.shadergraph"), "UniversalForwardOnly").SourceCode;
            foreach (var define in new[] { "_SPECULAR_SETUP", "_CLEARCOAT", "_NORMAL_DROPOFF_WS" })
                Assert.IsTrue(Regex.IsMatch(code, $@"#define\s+{define}\s+1"), define);
        }
    }
}
