using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Clrain.ShaderGraphMasterNodes.Tests
{
    /// <summary>
    /// Renders one sphere per example material and compares the result between rendering paths. It uses its
    /// own scene and its own pipeline asset, so project settings are only switched while the tests run.
    /// The images are left in Temp/MasterNodeTests.
    /// </summary>
    public class RenderPathTests
    {
        // Custom Unlit as saved by version 1 of this package. It adds up four Additional Light nodes by index.
        const string k_Version1 = "Version 1 Custom Unlit";
        const string k_CustomPasses = "Custom Lit Passes Material";
        const string k_CustomPassesNoRim = "Lit Custom Passes Without Rim";
        const string k_TestGraphs = "Packages/com.clrain.shadergraph-masternodes/Tests/Editor/Graphs/";

        const string k_Outline = "Custom Outline Material";
        const string k_Template = "Custom Template Material";
        const string k_TemplateOff = "Unlit Custom Template Off";
        const string k_UrpUnlit = "URP Unlit Pattern";

        // The first entry is URP's own Lit, which shows that the setup itself is comparable.
        static readonly string[] s_LitMaterials = { "URP Lit Material", "Custom Lit Material", "Custom Unlit Material", k_CustomPasses, k_Version1, k_CustomPassesNoRim, "Custom Toon Material", "Custom Blocks Material", k_Outline };
        static readonly string[] s_Materials = s_LitMaterials.Concat(new[] { k_Template, k_TemplateOff, k_UrpUnlit }).ToArray();
        static readonly RenderingMode[] s_OtherPaths = { RenderingMode.ForwardPlus, RenderingMode.Deferred, RenderingMode.DeferredPlus };

        const int k_Size = 128;
        const float k_Tolerance = 0.03f; // URP Lit itself differs by about 0.02 between Forward and Deferred.
        const float k_Spacing = 3f;

        readonly List<Object> m_Created = new();
        readonly Dictionary<(RenderingMode, bool), Color[][]> m_Images = new();
        RenderPipelineAsset m_PreviousPipeline;
        (AmbientMode mode, Color color, float reflections) m_PreviousEnvironment;
        bool m_PreviousAsync;
        UniversalRendererData m_Renderer;
        GameObject m_FarLights;
        Light[] m_SceneLights;
        Camera m_Camera;

        [OneTimeSetUp]
        public void SetUp()
        {
            m_PreviousPipeline = QualitySettings.renderPipeline;
            m_PreviousAsync = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;

            m_Renderer = Keep(ScriptableObject.CreateInstance<UniversalRendererData>());
            var pipeline = Keep(UniversalRenderPipelineAsset.Create(m_Renderer));
            pipeline.shadowDistance = 50;
            QualitySettings.renderPipeline = pipeline;

            // Dim enough that no channel clips, which would hide differences.
            m_PreviousEnvironment = (RenderSettings.ambientMode, RenderSettings.ambientLight, RenderSettings.reflectionIntensity);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.05f, 0.05f);
            RenderSettings.reflectionIntensity = 0;

            m_SceneLights = Array.FindAll(Object.FindObjectsByType<Light>(), l => l.enabled);
            foreach (var light in m_SceneLights) light.enabled = false;

            m_Camera = Create("Camera").AddComponent<Camera>();
            m_Camera.transform.position = new Vector3(0, 0, -10);
            m_Camera.clearFlags = CameraClearFlags.SolidColor;
            m_Camera.backgroundColor = Color.black;
            m_Camera.orthographic = true;
            m_Camera.orthographicSize = 1;

            for (int i = 0; i < s_Materials.Length; i++)
            {
                // A name that is not a material of the examples is a graph of the tests.
                var testGraph = AssetDatabase.LoadAssetAtPath<Shader>(k_TestGraphs + s_Materials[i] + ".shadergraph");
                var material = testGraph != null
                    ? Keep(new Material(testGraph))
                    : AssetDatabase.LoadAssetAtPath<Material>($"Assets/Examples/Materials/{s_Materials[i]}.mat");
                if (material == null) Assert.Ignore("Example materials are only part of the repository, not of the package.");
                if (s_Materials[i] == k_Outline)
                {
                    // The default outline is thinner than a pixel of these small images, and black like the background.
                    material = Keep(new Material(material));
                    material.SetFloat("_OutlineWidth", 20);
                    material.SetColor("_OutlineColor", Color.magenta);
                }
                var sphere = Keep(GameObject.CreatePrimitive(PrimitiveType.Sphere));
                sphere.transform.position = new Vector3(i * k_Spacing, 0, 0);
                sphere.GetComponent<Renderer>().sharedMaterial = material;

                // Three lights per sphere stay below the per-object limit of Forward, so every path sees the same lights.
                AddPointLight(null, sphere.transform.position + new Vector3(-1.0f, 0.3f, -0.8f), Color.red, 1.4f, 0.4f);
                AddPointLight(null, sphere.transform.position + new Vector3(1.0f, 0.3f, -0.8f), Color.green, 1.4f, 0.4f);
                AddPointLight(null, sphere.transform.position + new Vector3(0, -1.0f, -0.8f), Color.blue, 1.4f, 0.4f);
            }

            var sun = Create("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.intensity = 0.15f;
            sun.transform.rotation = Quaternion.Euler(40, 30, 0);

            // In view of the camera but out of reach of the spheres. Close to the camera, so that they come
            // before the lights of the spheres in the light list of the scene.
            m_FarLights = Create("Far lights");
            for (int i = 0; i < s_Materials.Length; i++)
                AddPointLight(m_FarLights.transform, new Vector3(i * k_Spacing, 0, -8 - i * 0.1f), Color.white, 5, 10);
            m_FarLights.SetActive(false);
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            QualitySettings.renderPipeline = m_PreviousPipeline;
            ShaderUtil.allowAsyncCompilation = m_PreviousAsync;
            (RenderSettings.ambientMode, RenderSettings.ambientLight, RenderSettings.reflectionIntensity) = m_PreviousEnvironment;
            if (m_SceneLights != null) foreach (var light in m_SceneLights) if (light != null) light.enabled = true;
            for (int i = m_Created.Count - 1; i >= 0; i--) Object.DestroyImmediate(m_Created[i]);
        }

        [Test]
        public void LooksTheSameAsForward([ValueSource(nameof(s_Materials))] string material, [ValueSource(nameof(s_OtherPaths))] RenderingMode path)
        {
            Compare(Render(RenderingMode.Forward, false)[Index(material)], Render(path, false)[Index(material)]);
        }

        // The index of an additional light is per object in Forward but per scene in Forward+.
        [Test]
        public void IgnoresLightsOutOfReach([ValueSource(nameof(s_Materials))] string material, [Values(RenderingMode.Forward, RenderingMode.ForwardPlus)] RenderingMode path)
        {
            Compare(Render(path, false)[Index(material)], Render(path, true)[Index(material)]);
        }

        [Test]
        public void AdditionalLightsNodeEqualsIndexedNodes([Values(RenderingMode.Forward, RenderingMode.ForwardPlus)] RenderingMode path)
        {
            var images = Render(path, false);
            Compare(images[Index(k_Version1)], images[Index("Custom Unlit Material")]);
        }

        // Its HLSL is not a copy, so this also tells when an update of URP changes what a Lit pass has to do.
        [Test]
        public void CustomPassesWithoutRimEqualUrpLit([Values] RenderingMode path)
        {
            var images = Render(path, false);
            Compare(images[Index("Custom Lit Material")], images[Index(k_CustomPassesNoRim)], 0.002f);
        }

        [Test]
        public void RimLightIsVisible([Values] RenderingMode path)
        {
            // Halfway between the center and the top, and near the top edge of the sphere.
            var images = Render(path, false);
            Color Difference(int y) => images[Index(k_CustomPasses)][y * k_Size + k_Size / 2] - images[Index(k_CustomPassesNoRim)][y * k_Size + k_Size / 2];
            Assert.Less(Difference(k_Size / 2).b, 0.01f);
            Assert.Greater(Difference(k_Size * 73 / 100).b, 0.1f);
        }

        [Test]
        public void OutlineSurroundsUrpLit([Values] RenderingMode path)
        {
            var images = Render(path, false);
            Compare(images[Index("Custom Lit Material")], images[Index(k_Outline)], 0.002f);

            // The radius of the sphere is a quarter of the image.
            Color pixel = images[Index(k_Outline)][k_Size / 2 * k_Size + k_Size * 3 / 4 + 1];
            Assert.Greater(Mathf.Min(pixel.r, pixel.b) - pixel.g, 0.5f, $"The outline is missing: {pixel}");
        }

        [Test]
        public void OwnTemplateWithoutSupersamplingEqualsUrpUnlit([Values] RenderingMode path)
        {
            var images = Render(path, false);
            Compare(images[Index(k_UrpUnlit)], images[Index(k_TemplateOff)], 0.002f);
        }

        // The pattern of the graph is black and white. Only averaging makes gray.
        [Test]
        public void SupersamplingSmoothsThePattern([Values] RenderingMode path)
        {
            var images = Render(path, false);
            int Gray(string material) => images[Index(material)].Count(c => c.g > 0.2f && c.g < 0.8f);
            Assert.Greater(Gray(k_Template), Gray(k_TemplateOff) * 3);
        }

        // Guards the tests above against comparing images in which the lights do nothing.
        [Test]
        public void IsLit([ValueSource(nameof(s_LitMaterials))] string material)
        {
            var pixels = Render(RenderingMode.Forward, false)[Index(material)];
            Color left = pixels[k_Size / 2 * k_Size + k_Size * 32 / 100], right = pixels[k_Size / 2 * k_Size + k_Size * 68 / 100];
            Assert.Greater(left.r - left.g, 0.1f, $"The red light on the left is missing: {left}");
            Assert.Greater(right.g - right.r, 0.1f, $"The green light on the right is missing: {right}");
        }

        static int Index(string material) => Array.IndexOf(s_Materials, material);

        static void Compare(Color[] expected, Color[] actual, float tolerance = k_Tolerance)
        {
            double sum = 0;
            int count = 0;
            for (int y = 0; y < k_Size; y++)
            for (int x = 0; x < k_Size; x++)
            {
                // A sphere fills half of the image. Stay clear of its anti-aliased edge.
                var p = new Vector2(x + 0.5f, y + 0.5f) / k_Size * 2 - Vector2.one;
                if (p.magnitude > 0.45f) continue;
                Color a = expected[y * k_Size + x], b = actual[y * k_Size + x];
                sum += Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b));
                count++;
            }
            Assert.Less(sum / count, tolerance, "Mean color difference");
        }

        Color[][] Render(RenderingMode path, bool farLights)
        {
            if (m_Images.TryGetValue((path, farLights), out var images)) return images;

            m_Renderer.renderingMode = path;
            m_Renderer.SetDirty();
            m_FarLights.SetActive(farLights);
            images = new Color[s_Materials.Length][];
            for (int i = 0; i < images.Length; i++)
            {
                m_Camera.transform.position = new Vector3(i * k_Spacing, 0, -10);
                images[i] = Capture($"{path}{(farLights ? "_farlights" : "")}_{s_Materials[i]}");
            }
            return m_Images[(path, farLights)] = images;
        }

        Color[] Capture(string name)
        {
            var target = new RenderTexture(k_Size, k_Size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var texture = new Texture2D(k_Size, k_Size, TextureFormat.RGBA32, false);
            var previous = RenderTexture.active;
            try
            {
                RenderPipeline.SubmitRenderRequest(m_Camera, new RenderPipeline.StandardRequest { destination = target });
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, k_Size, k_Size), 0, 0);
                Directory.CreateDirectory("Temp/MasterNodeTests");
                File.WriteAllBytes($"Temp/MasterNodeTests/{name}.png", texture.EncodeToPNG());
                return texture.GetPixels();
            }
            finally
            {
                RenderTexture.active = previous;
                Object.DestroyImmediate(texture);
                Object.DestroyImmediate(target);
            }
        }

        void AddPointLight(Transform parent, Vector3 position, Color color, float range, float intensity)
        {
            var light = Create("Point light").AddComponent<Light>();
            light.transform.SetParent(parent);
            light.transform.position = position;
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
        }

        GameObject Create(string name) => Keep(new GameObject(name));

        T Keep<T>(T created) where T : Object
        {
            m_Created.Add(created);
            return created;
        }
    }
}
