#if UNITY_6000_7_OR_NEWER
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// URP's Lit with one more pass: it draws the back faces again, a little larger and in one color. The width and the
    /// color are material properties that come from the master node instead of the Blackboard.
    /// </summary>
    sealed class LitOutlineSubTarget : WrapperSubTarget<UniversalLitSubTarget>
    {
        static readonly GUID kSourceCodeGuid = new GUID("4f70b74871e14a3e97afb0f970344811"); // LitOutlineSubTarget.cs

        public const string ColorProperty = "_OutlineColor";
        public const string WidthProperty = "_OutlineWidth";

        static readonly BlockFieldDescriptor[] s_PixelBlocks =
        {
            BlockFields.SurfaceDescription.Alpha,
            BlockFields.SurfaceDescription.AlphaClipThreshold,
        };

        // The vertex function pushes the vertices along the normal.
        static readonly FieldCollection s_RequiredFields = new()
        {
            StructFields.Varyings.normalWS,
        };

        static readonly RenderStateCollection s_RenderStates = new()
        {
            RenderState.Cull(Cull.Front),
            RenderState.Blend(Blend.One, Blend.Zero),
            RenderState.ZTest(ZTest.LEqual),
            RenderState.ZWrite(ZWrite.On),
        };

        public LitOutlineSubTarget()
        {
            displayName = SampleName.Prefix + "Lit + Outline Pass";
        }

        protected override ShaderID shaderID => ShaderID.SG_Lit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            // Lit only adds its own inspector if there is none yet.
            context.AddCustomEditorForRenderPipeline(typeof(LitOutlineGUI).FullName, typeof(UniversalRenderPipelineAsset));
            base.Setup(ref context);
        }

        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader)
        {
            // Through a transparent surface, the outline would show as a solid back side.
            if (target.surfaceType == SurfaceType.Transparent)
                return subShader;

            foreach (var item in subShader.passes)
            {
                if (item.descriptor.lightMode is not ("UniversalForward" or "UniversalForwardOnly"))
                    continue;

                // PassDescriptor is a struct, so this is a copy. It keeps the settings of the target.
                var pass = item.descriptor;
                pass.displayName = "Outline";
                pass.referenceName = "SHADERPASS_UNLIT";
                // URP draws one pass per light mode. This one belongs to shaders without a light mode, and URP
                // draws it in every rendering path in addition to UniversalForward and UniversalGBuffer.
                pass.lightMode = "SRPDefaultUnlit";
                pass.validPixelBlocks = s_PixelBlocks;
                pass.requiredFields = s_RequiredFields;
                pass.renderStates = s_RenderStates;
                pass.keywords = pass.keywords.WithoutLighting();
                pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", PackagePaths.ShaderLibrary + "LitOutline/OutlinePass.hlsl");

                subShader.passes = new PassCollection { subShader.passes, pass };
                break;
            }
            return subShader;
        }

        public override void CollectShaderProperties(PropertyCollector collector, GenerationMode generationMode)
        {
            base.CollectShaderProperties(collector, generationMode);

            // Shader Graph declares them in the Properties block and in the constant buffer of every pass, which the
            // SRP Batcher asks for.
            collector.AddShaderProperty(new ColorShaderProperty
            {
                displayName = "Outline Color",
                overrideReferenceName = ColorProperty,
                value = Color.black,
            });
            collector.AddShaderProperty(new Vector1ShaderProperty
            {
                displayName = "Outline Width",
                overrideReferenceName = WidthProperty,
                floatType = FloatType.Slider,
                rangeValues = new Vector2(0, 20),
                value = 4,
            });
        }

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Lit + Outline Pass Shader Graph", priority = MasterNodeMenu.Priority + 6)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<LitOutlineSubTarget>(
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
