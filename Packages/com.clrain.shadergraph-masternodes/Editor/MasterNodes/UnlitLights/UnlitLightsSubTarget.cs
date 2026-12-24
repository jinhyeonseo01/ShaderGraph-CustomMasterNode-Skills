#if UNITY_6000_7_OR_NEWER
using System;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// An Unlit master node whose graph can read every light. Two things make that possible: the forward pass gets the
    /// multi_compile keywords in <see cref="s_LightKeywords"/>, and a fragment function that adds no lighting of its
    /// own, UnlitLightsPass.hlsl. Build the lighting in the graph with the nodes under Input/Lighting.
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

        // URP's HLSL hides each lighting feature behind an #if. Without the keyword, the code is not in the shader and
        // the light nodes return a default, for example no shadow. URP turns the keywords on and off at run time,
        // depending on the renderer and the scene, so they have to be multi_compile: shader_feature only keeps
        // what the materials use. Every line multiplies the variants, so remove what your project never needs.
        static readonly KeywordDescriptor[] s_LightKeywords =
        {
            // Realtime lights.
            CoreKeywordDescriptors.MainLightShadows,       // _MAIN_LIGHT_SHADOWS, _CASCADE, _SCREEN
            CoreKeywordDescriptors.AdditionalLights,       // _ADDITIONAL_LIGHTS, _VERTEX
            CoreKeywordDescriptors.AdditionalLightShadows, // _ADDITIONAL_LIGHT_SHADOWS
            CoreKeywordDescriptors.ShadowsSoft,            // _SHADOWS_SOFT, _LOW, _MEDIUM, _HIGH
            CoreKeywordDescriptors.ClusterLightLoop,       // _CLUSTER_LIGHT_LOOP: Forward+ and Deferred+
            CoreKeywordDescriptors.LightFalloffQuadratic,  // _LIGHT_FALLOFF_QUADRATIC
            CoreKeywordDescriptors.LightCookies,           // _LIGHT_COOKIES
            CoreKeywordDescriptors.LightLayers,            // _LIGHT_LAYERS

            // Baked light: the Baked GI, Shadow Mask and Mix Realtime And BakedGI nodes.
            CoreKeywordDescriptors.StaticLightmap,
            CoreKeywordDescriptors.DynamicLightmap,
            CoreKeywordDescriptors.DirectionalLightmapCombined,
            CoreKeywordDescriptors.UseLegacyLightmaps,
            CoreKeywordDescriptors.LightmapBicubicSampling,
            CoreKeywordDescriptors.LightmapShadowMixing,
            CoreKeywordDescriptors.ShadowsShadowmask,
            CoreKeywordDescriptors.EvaluateSh,

            // Reflection probes, for Custom Function nodes that call GlossyEnvironmentReflection.
            CoreKeywordDescriptors.ReflectionProbeBlending,
            CoreKeywordDescriptors.ReflectionProbeBoxProjection,
            CoreKeywordDescriptors.ReflectionProbeAtlas,
            CoreKeywordDescriptors.ReflectionProbeRotation,

            // The rest of the picture: occlusion, decals, fog, exposure, Rendering Debugger.
            CoreKeywordDescriptors.ScreenSpaceAmbientOcclusion,
            CoreKeywordDescriptors.DBuffer,
            CoreKeywordDescriptors.VolumetricFog,
            CoreKeywordDescriptors.Exposure,
            CoreKeywordDescriptors.DebugDisplay,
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

        // Keywords that Lit adds for the settings of the target and of the material, not for its lighting.
        static bool IsSurfaceSetting(KeywordDescriptor keyword) =>
            keyword.definition == KeywordDefinition.ShaderFeature && keyword.referenceName != "_SCREENSPACEREFLECTIONS_OFF" ||
            keyword.displayName == CoreKeywordDescriptors.LODFadeCrossFade.displayName ||
            keyword.displayName == CoreKeywordDescriptors.FogMode.displayName;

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
                        pass.keywords = pass.keywords.Where(IsSurfaceSetting).With(s_LightKeywords);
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

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Unlit + Lights Shader Graph", priority = MasterNodeMenu.Priority + 2)]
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
