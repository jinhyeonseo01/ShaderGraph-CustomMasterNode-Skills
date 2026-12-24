using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Clrain.ShaderGraphMasterNodes.Tests
{
    public class PackageStructureTests
    {
        const string k_Package = "Packages/com.clrain.shadergraph-masternodes";

        static string[] Files(string folder, string pattern) =>
            Directory.GetFiles(Path.GetFullPath($"{k_Package}/{folder}"), pattern, SearchOption.AllDirectories);

        // Shader Graph re-imports graphs when a tracked source file changes. A GUID that points
        // anywhere else silently turns that off.
        [Test]
        public void SourceGuidsPointAtTheFileThatDeclaresThem()
        {
            foreach (var file in Files("Editor", "*.cs"))
            foreach (Match match in Regex.Matches(File.ReadAllText(file), "new (?:UnityEngine\\.)?GUID\\(\"([0-9a-f]{32})\"\\)"))
            {
                var tracked = AssetDatabase.GUIDToAssetPath(match.Groups[1].Value);
                Assert.AreEqual(Path.GetFileName(file), Path.GetFileName(tracked), $"Wrong source GUID in {file}");
            }
        }

        // Every file compiled into URP's editor assembly must disappear on editors it was not written for.
        [Test]
        public void EditorSourcesAreVersionGuarded()
        {
            var unguarded = Files("Editor", "*.cs").Where(f => !File.ReadAllText(f).TrimStart('\uFEFF').StartsWith("#if UNITY_6000_7_OR_NEWER"));
            Assert.IsEmpty(unguarded);
        }

        // Users have to be able to tell the samples from what URP ships.
        [Test]
        public void NamesInMenusStartWithTheSamplePrefix()
        {
            var names = Files("Editor", "*.cs").SelectMany(File.ReadLines).Where(line =>
                line.Contains("[Title(") || line.Contains("[MenuItem(") || Regex.IsMatch(line, @"^\s+displayName = .*;")).ToArray();
            Assert.IsNotEmpty(names);
            Assert.IsEmpty(names.Where(line => !line.Contains("SampleName.Prefix + \"")));
        }

        // A target that implements ILegacyTarget takes over URP's own graphs when they are upgraded from
        // the old master node format.
        [TestCase("Runtime/Materials/PhysicalMaterial3DsMax/PhysicalMaterial3DsMax.shadergraph")]
        [TestCase("Runtime/Materials/ArnoldStandardSurface/ArnoldStandardSurface.shadergraph")]
        [TestCase("Shaders/AutodeskInteractive/AutodeskInteractive.shadergraph")]
        [TestCase("Runtime/Materials/PhysicalMaterial3DsMax/PhysicalMaterial3DsMaxTransparent.shadergraph")]
        [TestCase("Runtime/Materials/ArnoldStandardSurface/ArnoldStandardSurfaceTransparent.shadergraph")]
        [TestCase("Shaders/AutodeskInteractive/AutodeskInteractiveMasked.shadergraph")]
        [TestCase("Shaders/AutodeskInteractive/AutodeskInteractiveTransparent.shadergraph")]
        public void StockUrpGraphsDoNotUseThisPackage(string graph)
        {
            // The import result may be older than the code under test.
            var path = "Packages/com.unity.render-pipelines.universal/" + graph;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
            Assert.IsNotNull(shader);
            var subshader = ShaderUtil.GetShaderData(shader).GetSubshader(0);
            for (int i = 0; i < subshader.PassCount; i++)
                Assert.IsFalse(subshader.GetPass(i).SourceCode.Contains(k_Package), $"Pass '{subshader.GetPass(i).Name}' uses this package.");
        }
    }
}
