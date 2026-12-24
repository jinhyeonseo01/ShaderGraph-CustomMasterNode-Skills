#if UNITY_6000_7_OR_NEWER
using System;
using System.Globalization;
using System.Linq;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// URP's Unlit, built from a pass template of our own. The template decides everything Shader Graph writes into a
    /// pass, so it can do what no include file can. Here it runs the graph several times per pixel.
    /// The files are in the Templates folder next to this one.
    /// </summary>
    sealed class UnlitTemplateSubTarget : WrapperSubTarget<UniversalUnlitSubTarget>
    {
        static readonly GUID kSourceCodeGuid = new GUID("895fe0ae88f7466eb3f82a30425b5596"); // UnlitTemplateSubTarget.cs

        const string k_Templates = PackagePaths.Root + "Editor/MasterNodes/UnlitTemplate/Templates";

        internal enum SampleCount { Off = 1, X4 = 4, X8 = 8, X16 = 16 }

        [SerializeField]
        SampleCount m_Supersampling = SampleCount.X8;

        public UnlitTemplateSubTarget()
        {
            displayName = SampleName.Prefix + "Unlit + Custom Template";
        }

        protected override ShaderID shaderID => ShaderID.SG_Unlit;

        public override void Setup(ref TargetSetupContext context)
        {
            // Shader Graph itself adds the templates as dependencies, so saving one also rebuilds the graphs.
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader) => subShader.EditPasses(pass =>
        {
            // Each pass has a template of its own. The others keep the one of URP.
            if (pass.displayName != "Unlit")
                return pass;

            // 1. The template of the pass.
            pass.passTemplatePath = k_Templates + "/SupersampledPass.template";

            // 2. Where the template finds the files that it includes. The last folder wins.
            pass.sharedTemplateDirectories = pass.sharedTemplateDirectories.Append(k_Templates).ToArray();

            // 3. Text for splice commands of our own.
            pass.additionalCommands = new AdditionalCommandCollection
            {
                new AdditionalCommandDescriptor("SampleCount", ((int)m_Supersampling).ToString()),
                new AdditionalCommandDescriptor("SampleOffsets", GetSampleOffsets((int)m_Supersampling)),
            };

            pass.includes = pass.includes.Replace("UnlitPass.hlsl", PackagePaths.ShaderLibrary + "UnlitTemplate/ForwardPass.hlsl");

            // URP's Unlit only adds these to its own class, not to one that wraps it.
            pass.defines = pass.defines.With("UNLIT_DEFAULT_DECAL_BLENDING").With("UNLIT_DEFAULT_SSAO");
            return pass;
        });

        // Spreads any number of points evenly over the pixel (the R2 sequence), in pixels from its center.
        static string GetSampleOffsets(int count)
        {
            if (count == 1)
                return "float2(0, 0)";

            static string Coordinate(double value) => (value - Math.Floor(value) - 0.5).ToString("0.0000", CultureInfo.InvariantCulture);
            return string.Join(", ", Enumerable.Range(1, count).Select(i => $"float2({Coordinate(i * 0.7548777)}, {Coordinate(i * 0.5698403)})"));
        }

        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
        {
            target.AddDefaultMaterialOverrideGUI(ref context, onChange, registerUndo);
            target.AddDefaultSurfacePropertiesGUI(ref context, onChange, registerUndo, showReceiveShadows: false);

            const string tooltip = "How often the graph runs per pixel. The cost of the graph grows by the same factor.";
            context.AddProperty("Supersampling", tooltip, 0, new EnumField(SampleCount.X8) { value = m_Supersampling }, evt =>
            {
                if (Equals(m_Supersampling, evt.newValue))
                    return;

                registerUndo("Change Supersampling");
                m_Supersampling = (SampleCount)evt.newValue;
                onChange();
            });
        }

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Unlit + Custom Template Shader Graph", priority = MasterNodeMenu.Priority + 3)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<UnlitTemplateSubTarget>(
            BlockFields.VertexDescription.Position,
            BlockFields.VertexDescription.Normal,
            BlockFields.VertexDescription.Tangent,
            BlockFields.SurfaceDescription.BaseColor);
    }
}
#endif
