#if UNITY_6000_7_OR_NEWER
using System;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// Example 2: an Unlit master node whose graph can read every light. It is URP's Lit with the lighting taken out:
    /// the passes keep the keywords for lights, shadows and lightmaps, but the forward pass gets another fragment
    /// function, UnlitLightsPass.hlsl. Build the lighting in the graph with the nodes under Input/Lighting.
    /// </summary>
    [FormerName("UnityEditor.Rendering.Universal.ShaderGraph.UniversalCustomSubTarget")]
    sealed class UnlitLightsSubTarget : WrapperSubTarget<UniversalLitSubTarget>
    {
        static readonly GUID kSourceCodeGuid = new GUID("ff151000727f5c6438e9c0c5612881fb"); // UnlitLightsSubTarget.cs

        static readonly BlockFieldDescriptor[] s_FragmentBlocks =
        {
            BlockFields.SurfaceDescription.BaseColor,
            BlockFields.SurfaceDescription.Emission,
            BlockFields.SurfaceDescription.Alpha,
            BlockFields.SurfaceDescription.AlphaClipThreshold,
        };

        static readonly BlockFieldDescriptor[] s_DepthNormalsBlocks =
        {
            BlockFields.SurfaceDescription.NormalOS,
            BlockFields.SurfaceDescription.NormalTS,
            BlockFields.SurfaceDescription.NormalWS,
            BlockFields.SurfaceDescription.Alpha,
            BlockFields.SurfaceDescription.AlphaClipThreshold,
        };

        // What the fragment function reads. What the graph reads is added by Shader Graph.
        static readonly FieldCollection s_ForwardFields = new()
        {
            StructFields.Varyings.positionWS,
            StructFields.Varyings.normalWS,
        };

        [SerializeField]
        bool m_DefaultSSAO = true;

        public UnlitLightsSubTarget()
        {
            displayName = SampleName.Prefix + "Unlit + Lights";
            // Preserve Specular blends as if the shader had multiplied its color by alpha, which only Lit does.
            inner.blendModePreserveSpecular = false;
        }

        // Version 3 moved the Lit settings into the inner SubTarget.
        public override int latestVersion => 3;

        // The material inspector and keyword setup of Lit, because the shader has the keywords of Lit.
        protected override ShaderID shaderID => ShaderID.SG_Lit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader)
        {
            subShader.customTags = subShader.customTags.Replace(UniversalTarget.kLitMaterialTypeTag, UniversalTarget.kUnlitMaterialTypeTag);

            return subShader.EditPasses(pass =>
            {
                switch (pass.lightMode)
                {
                    case "UniversalForward":
                        // ForwardOnly is also drawn in Deferred, after the lights of the GBuffer.
                        pass.displayName = "Unlit + Lights";
                        pass.referenceName = "SHADERPASS_UNLIT";
                        pass.lightMode = "UniversalForwardOnly";
                        pass.validPixelBlocks = s_FragmentBlocks;
                        pass.requiredFields = s_ForwardFields;
                        pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", PackagePaths.ShaderLibrary + "UnlitLightsPass.hlsl");
                        if (m_DefaultSSAO)
                            pass.defines = pass.defines.With("UNLIT_LIGHTS_DEFAULT_SSAO");
                        return pass;

                    case "UniversalGBuffer":
                        // The GBuffer has no room for a finished color: Deferred would light it again.
                        return null;

                    case "DepthNormals":
                        // Objects outside the GBuffer need the ForwardOnly name here as well, or Deferred skips them.
                        pass.displayName = "DepthNormalsOnly";
                        pass.referenceName = "SHADERPASS_DEPTHNORMALSONLY";
                        pass.lightMode = "DepthNormalsOnly";
                        pass.validPixelBlocks = s_DepthNormalsBlocks;
                        pass.keywords = pass.keywords.Without("_WRITE_SMOOTHNESS", "_SCREENSPACEREFLECTIONS_OFF"); // There is no Smoothness block.
                        return pass;

                    default:
                        return pass;
                }
            });
        }

        // Lit's blocks without those that only describe how a surface reflects light.
        public override void GetActiveBlocks(ref TargetActiveBlockContext context)
        {
            bool hasAlphaClip = target.alphaClip || target.allowMaterialOverride;
            context.AddBlock(UniversalBlockFields.VertexDescription.MotionVector, target.additionalMotionVectorMode == AdditionalMotionVectorMode.Custom);
            context.AddBlock(BlockFields.SurfaceDescription.NormalOS, inner.normalDropOffSpace == NormalDropOffSpace.Object);
            context.AddBlock(BlockFields.SurfaceDescription.NormalTS, inner.normalDropOffSpace == NormalDropOffSpace.Tangent);
            context.AddBlock(BlockFields.SurfaceDescription.NormalWS, inner.normalDropOffSpace == NormalDropOffSpace.World);
            context.AddBlock(BlockFields.SurfaceDescription.Emission);
            context.AddBlock(BlockFields.SurfaceDescription.Alpha, target.surfaceType == SurfaceType.Transparent || hasAlphaClip);
            context.AddBlock(BlockFields.SurfaceDescription.AlphaClipThreshold, hasAlphaClip);
        }

        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
        {
            target.AddDefaultMaterialOverrideGUI(ref context, onChange, registerUndo);
            target.AddDefaultSurfacePropertiesGUI(ref context, onChange, registerUndo, showReceiveShadows: true);

            context.AddProperty("Fragment Normal Space", new EnumField(NormalDropOffSpace.Tangent) { value = inner.normalDropOffSpace }, evt =>
            {
                if (Equals(inner.normalDropOffSpace, evt.newValue))
                    return;

                registerUndo("Change Fragment Normal Space");
                inner.normalDropOffSpace = (NormalDropOffSpace)evt.newValue;
                onChange();
            });

            const string tooltip = "Darkens Base Color by screen space ambient occlusion. Turn it off when the graph uses the Ambient Occlusion node.";
            context.AddProperty("Default SSAO", tooltip, 0, new Toggle { value = m_DefaultSSAO }, evt =>
            {
                if (m_DefaultSSAO == evt.newValue)
                    return;

                registerUndo("Change Default SSAO");
                m_DefaultSSAO = evt.newValue;
                onChange();
            });
        }

        [Serializable]
        class Version2
        {
            public NormalDropOffSpace m_NormalDropOffSpace = NormalDropOffSpace.Tangent;
        }

        public override void OnAfterDeserialize(string json)
        {
            base.OnAfterDeserialize(json);
            if (sgVersion < 3)
                inner.normalDropOffSpace = JsonUtility.FromJson<Version2>(json).m_NormalDropOffSpace;
        }

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Unlit + Lights Shader Graph", priority = MasterNodeMenu.Priority + 1)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<UnlitLightsSubTarget>(
            BlockFields.VertexDescription.Position,
            BlockFields.VertexDescription.Normal,
            BlockFields.VertexDescription.Tangent,
            BlockFields.SurfaceDescription.BaseColor,
            BlockFields.SurfaceDescription.NormalTS,
            BlockFields.SurfaceDescription.Emission);
    }
}
#endif
