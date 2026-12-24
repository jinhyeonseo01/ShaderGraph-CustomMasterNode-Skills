using System.Collections.Generic;
using System.IO;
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

        static ShaderData.Pass Find(ShaderData.Subshader subshader, string lightMode) => Passes(subshader).Single(p => string.Equals(LightMode(p), lightMode, System.StringComparison.OrdinalIgnoreCase));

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

        [Test]
        public void LitCustomPassesReplacesEachPass()
        {
            var subshader = Load(k_ExampleGraphs + "Custom Lit Passes Shader.shadergraph");
            foreach (var (lightMode, file) in new[] { ("UniversalForward", "ForwardPass"), ("UniversalGBuffer", "GBufferPass"), ("Universal2D", "Universal2DPass") })
                StringAssert.Contains($"ShaderLibrary/LitCustomPasses/{file}.hlsl", Find(subshader, lightMode).SourceCode);
        }

        [Test]
        public void OwnTemplateIsUsedInTheForwardPassOnly()
        {
            var subshader = Load(k_ExampleGraphs + "Custom Template Shader.shadergraph");
            var withTemplate = Passes(subshader).Where(p => p.SourceCode.Contains("#define SUPERSAMPLING_COUNT 8")).Select(p => p.Name);
            CollectionAssert.AreEqual(new[] { "Unlit" }, withTemplate);
        }

        // The template starts as a copy, so an update of URP can add something that it does not have.
        [Test]
        public void OwnTemplateHasTheCommandsOfUrp()
        {
            static string[] Commands(string path) => Regex.Matches(File.ReadAllText(Path.GetFullPath(path)), @"^.*\$.*$", RegexOptions.Multiline).Select(m => m.Value.Trim()).ToArray();
            var own = Commands("Packages/com.clrain.shadergraph-masternodes/Editor/MasterNodes/UnlitTemplate/Templates/SupersampledPass.template");
            var urp = Commands("Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Templates/ShaderPass.template");
            CollectionAssert.IsNotEmpty(urp);
            CollectionAssert.IsSubsetOf(urp, own);
        }

        [Test]
        public void ToonIsNotInTheGBuffer([Values("Custom Toon Shader", "Custom Blocks Shader")] string graph)
        {
            var lightModes = Passes(Load(k_ExampleGraphs + graph + ".shadergraph")).Select(LightMode).ToArray();
            CollectionAssert.Contains(lightModes, "UniversalForwardOnly");
            CollectionAssert.Contains(lightModes, "DepthNormalsOnly");
            CollectionAssert.DoesNotContain(lightModes, "UniversalGBuffer");
        }

        [Test]
        public void CustomBlocksReachTheShader()
        {
            var code = Find(Load(k_ExampleGraphs + "Custom Blocks Shader.shadergraph"), "UniversalForwardOnly").SourceCode;
            foreach (var block in new[] { "ShadeColor", "ShadeThreshold", "ShadeSoftness" })
                StringAssert.Contains($"surface.{block} =", code);
        }

        // In a graph of URP's own Unlit, to show that the node does not depend on our master nodes.
        [Test]
        public void KeywordSwitchDeclaresItsKeyword()
        {
            var subshader = Load(k_ExampleGraphs + "Custom Keyword Node Shader.shadergraph", out var shader);
            const string pragma = "#pragma multi_compile _ CUSTOM_KEYWORD_NODE_ON";
            StringAssert.Contains(pragma, subshader.GetPass(0).SourceCode);
            StringAssert.DoesNotContain(pragma, Find(subshader, "ShadowCaster").SourceCode);
            Assert.IsTrue(shader.keywordSpace.FindKeyword("CUSTOM_KEYWORD_NODE_ON").isValid);
        }

        [Test]
        public void SpriteMainLightAddsKeywordsAndShadow()
        {
            var subshader = Load(k_ExampleGraphs + "2D/Custom 2D Shader.shadergraph");
            StringAssert.Contains("_MAIN_LIGHT_SHADOWS_CASCADE", Find(subshader, "UniversalForward").SourceCode);
            Assert.IsNotNull(Find(subshader, "ShadowCaster"));
        }

        // Without these the light nodes compile, but return no shadow or no light.
        [TestCase("_MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN")]
        [TestCase("_ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS")]
        [TestCase("_ADDITIONAL_LIGHT_SHADOWS")]
        [TestCase("_CLUSTER_LIGHT_LOOP")]
        [TestCase("_SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH")]
        [TestCase("_LIGHT_COOKIES")]
        [TestCase("_LIGHT_LAYERS")]
        [TestCase("LIGHTMAP_ON")]
        public void UnlitLightsInjectsLightKeywords(string keywords)
        {
            var code = Find(Load(k_ExampleGraphs + "Custom Unlit Shader.shadergraph"), "UniversalForwardOnly").SourceCode;
            Assert.AreEqual(1, Regex.Matches(code, $@"#pragma multi_compile(_fragment)? _ {keywords}\s*\n").Count);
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
