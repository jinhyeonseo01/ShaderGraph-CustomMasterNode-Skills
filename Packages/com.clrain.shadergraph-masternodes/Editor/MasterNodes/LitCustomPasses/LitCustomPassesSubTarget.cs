#if UNITY_6000_7_OR_NEWER
using System;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// URP's Lit with fragment functions of our own. One surface needs several passes: which one draws it depends on
    /// the renderer. So each of them gets its own HLSL file from ShaderLibrary/LitCustomPasses.
    /// With Rim Light off, the result is the same as URP's Lit.
    /// </summary>
    sealed class LitCustomPassesSubTarget : WrapperSubTarget<UniversalLitSubTarget>
    {
        static readonly GUID kSourceCodeGuid = new GUID("b2a9eeebb3314cafbcfb9ea5d83b6b0c"); // LitCustomPassesSubTarget.cs

        const string k_Passes = PackagePaths.ShaderLibrary + "LitCustomPasses/";

        // The blocks that a pass evaluates. URP's 2D pass has no Emission.
        static readonly BlockFieldDescriptor[] s_2DBlocks =
        {
            BlockFields.SurfaceDescription.BaseColor,
            BlockFields.SurfaceDescription.Emission,
            BlockFields.SurfaceDescription.Alpha,
            BlockFields.SurfaceDescription.AlphaClipThreshold,
        };

        [SerializeField]
        bool m_RimLight = true;

        public LitCustomPassesSubTarget()
        {
            displayName = SampleName.Prefix + "Lit + Custom Passes";
        }

        protected override ShaderID shaderID => ShaderID.SG_Lit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader) => subShader.EditPasses(pass =>
        {
            switch (pass.lightMode)
            {
                case "UniversalForward":
                case "UniversalForwardOnly": // Lit uses this name with Clear Coat, which the GBuffer cannot store.
                    pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", k_Passes + "ForwardPass.hlsl");
                    break;
                case "UniversalGBuffer":
                    pass.includes = pass.includes.Replace("PBRGBufferPass.hlsl", k_Passes + "GBufferPass.hlsl");
                    break;
                case "Universal2D":
                    pass.includes = pass.includes.Replace("PBR2DPass.hlsl", k_Passes + "Universal2DPass.hlsl");
                    pass.validPixelBlocks = s_2DBlocks;
                    break;
                default:
                    return pass; // Shadows, depth, motion vectors and so on stay as they are.
            }

            if (m_RimLight)
                pass.defines = pass.defines.With("LIT_CUSTOM_PASSES_RIM_LIGHT");
            return pass;
        });

        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
        {
            base.GetPropertiesGUI(ref context, onChange, registerUndo);

            context.AddProperty("Rim Light", "Adds the example effect in Surface.hlsl.", 0, new Toggle { value = m_RimLight }, evt =>
            {
                if (m_RimLight == evt.newValue)
                    return;

                registerUndo("Change Rim Light");
                m_RimLight = evt.newValue;
                onChange();
            });
        }

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Lit + Custom Passes Shader Graph", priority = MasterNodeMenu.Priority + 1)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<LitCustomPassesSubTarget>(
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
