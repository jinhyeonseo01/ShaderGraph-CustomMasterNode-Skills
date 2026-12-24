#if UNITY_6000_7_OR_NEWER
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// Example 1: URP's Lit with keywords added by the master node. Each name typed into Extra Keywords in the Graph
    /// Inspector becomes "#pragma multi_compile _ NAME" in every pass, without a keyword on the Blackboard.
    /// Without extra keywords the shader is the same as URP's Lit.
    /// </summary>
    [FormerName("UnityEditor.Rendering.Universal.ShaderGraph.UniversalCustomLitSubTarget")]
    sealed class LitKeywordsSubTarget : WrapperSubTarget<UniversalLitSubTarget>
    {
        static readonly GUID kSourceCodeGuid = new GUID("d37e3f76d9569fa4ca5b92ea3f0e45af"); // LitKeywordsSubTarget.cs

        [SerializeField]
        List<string> m_ExtraKeywords = new();

        public LitKeywordsSubTarget()
        {
            displayName = SampleName.Prefix + "Lit + Keywords";
        }

        // Version 3 moved the Lit settings into the inner SubTarget.
        public override int latestVersion => 3;

        protected override ShaderID shaderID => ShaderID.SG_Lit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader)
        {
            if (m_ExtraKeywords.Count == 0)
                return subShader;

            // multi_compile keeps both variants in a build, so scripts can switch the keyword at run time.
            // shader_feature would only keep the ones that materials in the build use.
            var keywords = m_ExtraKeywords.Select(name => new KeywordDescriptor
            {
                displayName = name,
                referenceName = name,
                type = KeywordType.Boolean,
                definition = KeywordDefinition.MultiCompile,
                scope = KeywordScope.Global, // Material.EnableKeyword and Shader.EnableKeyword both work.
            }).ToArray();

            // Every pass, because a keyword may move vertices or clip pixels. The shadow has to follow.
            return subShader.EditPasses(pass =>
            {
                pass.keywords = pass.keywords.With(keywords);
                return pass;
            });
        }

        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
        {
            base.GetPropertiesGUI(ref context, onChange, registerUndo);

            const string tooltip = "Keywords to compile the shader with and without, separated by commas. Each one doubles the number of variants.";
            var field = new TextField { value = string.Join(", ", m_ExtraKeywords), isDelayed = true };
            context.AddProperty("Extra Keywords", tooltip, 0, field, evt =>
            {
                var keywords = ParseKeywords(evt.newValue);
                if (keywords.SequenceEqual(m_ExtraKeywords))
                    return;

                registerUndo("Change Extra Keywords");
                m_ExtraKeywords = keywords;
                onChange();
            });
        }

        // Text that is not a valid HLSL name would break the shader, so it is dropped.
        internal static List<string> ParseKeywords(string text) => text
            .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(name => Regex.IsMatch(name, "^[A-Za-z_][A-Za-z0-9_]*$"))
            .Distinct()
            .ToList();

        [Serializable]
        class Version2
        {
            public WorkflowMode m_WorkflowMode = WorkflowMode.Metallic;
            public NormalDropOffSpace m_NormalDropOffSpace = NormalDropOffSpace.Tangent;
            public bool m_ClearCoat = false;
            public bool m_BlendModePreserveSpecular = true;
        }

        public override void OnAfterDeserialize(string json)
        {
            base.OnAfterDeserialize(json);
            if (sgVersion >= 3)
                return;

            var old = JsonUtility.FromJson<Version2>(json);
            inner.workflowMode = old.m_WorkflowMode;
            inner.normalDropOffSpace = old.m_NormalDropOffSpace;
            inner.clearCoat = old.m_ClearCoat;
            inner.blendModePreserveSpecular = old.m_BlendModePreserveSpecular;
        }

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Lit + Keywords Shader Graph", priority = MasterNodeMenu.Priority)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<LitKeywordsSubTarget>(
            BlockFields.VertexDescription.Position,
            BlockFields.VertexDescription.Normal,
            BlockFields.VertexDescription.Tangent,
            BlockFields.SurfaceDescription.BaseColor,
            BlockFields.SurfaceDescription.NormalTS,
            BlockFields.SurfaceDescription.Metallic,
            BlockFields.SurfaceDescription.Smoothness,
            BlockFields.SurfaceDescription.Emission,
            BlockFields.SurfaceDescription.Occlusion);
    }
}
#endif
