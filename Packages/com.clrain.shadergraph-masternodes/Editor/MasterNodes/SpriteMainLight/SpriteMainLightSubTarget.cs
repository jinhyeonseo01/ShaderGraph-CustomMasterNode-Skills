#if UNITY_6000_7_OR_NEWER
using UnityEditor.ShaderGraph;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// URP's Sprite Lit for the Universal Renderer (3D), where sprites normally get no light and cast no shadow. The
    /// nodes under Input/Lighting work in its graph, as in Unlit + Lights, and it has a shadow caster pass.
    /// With the 2D Renderer it is the same as Sprite Lit, because that renderer has no main light.
    /// </summary>
    [FormerName("UnityEditor.Rendering.Universal.ShaderGraph.UniversalCustomSpriteCustomLitSubTarget")]
    sealed class SpriteMainLightSubTarget : WrapperSubTarget<UniversalSpriteLitSubTarget>
    {
        static readonly UnityEngine.GUID kSourceCodeGuid = new UnityEngine.GUID("526be06ad0f94394b523ad9f8f49bcc9"); // SpriteMainLightSubTarget.cs

        // See UnlitLightsSubTarget.cs for what these are and why they are multi_compile.
        static readonly KeywordDescriptor[] s_LightKeywords =
        {
            CoreKeywordDescriptors.MainLightShadows,
            CoreKeywordDescriptors.AdditionalLights,
            CoreKeywordDescriptors.AdditionalLightShadows,
            CoreKeywordDescriptors.ShadowsSoft,
            CoreKeywordDescriptors.ClusterLightLoop,
            CoreKeywordDescriptors.LightCookies,
            CoreKeywordDescriptors.LightLayers,
        };

        public SpriteMainLightSubTarget()
        {
            displayName = SampleName.Prefix + "Sprite + Main Light";
        }

        protected override ShaderID shaderID => ShaderID.SG_SpriteLit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader)
        {
            // Sprites have two color passes: the 2D Renderer draws Universal2D, the Universal Renderer this one.
            subShader = subShader.EditPasses(pass =>
            {
                if (pass.lightMode == "UniversalForward")
                    pass.keywords = pass.keywords.With(s_LightKeywords);
                return pass;
            });

            // The passes that URP's own master nodes share are public in CorePasses and can be added as they are.
            if (target.castShadows)
                subShader.passes = new PassCollection { subShader.passes, CorePasses.ShadowCaster(target) };
            return subShader;
        }

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Sprite + Main Light Shader Graph", priority = MasterNodeMenu.Priority + 7)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<SpriteMainLightSubTarget>(
            BlockFields.VertexDescription.Position,
            BlockFields.VertexDescription.Normal,
            BlockFields.VertexDescription.Tangent,
            BlockFields.SurfaceDescription.BaseColor,
            UniversalBlockFields.SurfaceDescription.SpriteMask,
            BlockFields.SurfaceDescription.NormalTS,
            BlockFields.SurfaceDescription.Alpha);
    }
}
#endif
