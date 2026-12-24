#if UNITY_6000_7_OR_NEWER
using System.Linq;
using UnityEditor.ShaderGraph;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// Lit + Toon Lighting with new blocks in the master stack, so that the graph decides per pixel what the shade looks
    /// like. It wraps our own master node, which works the same way as wrapping one of URP.
    /// </summary>
    sealed class LitCustomBlocksSubTarget : WrapperSubTarget<LitToonSubTarget>
    {
        static readonly UnityEngine.GUID kSourceCodeGuid = new UnityEngine.GUID("e918dc280b72443d8eb880292ff68c8b"); // LitCustomBlocksSubTarget.cs

        static readonly BlockFieldDescriptor[] s_Blocks =
        {
            ToonBlockFields.SurfaceDescription.ShadeColor,
            ToonBlockFields.SurfaceDescription.ShadeThreshold,
            ToonBlockFields.SurfaceDescription.ShadeSoftness,
        };

        public LitCustomBlocksSubTarget()
        {
            displayName = SampleName.Prefix + "Lit + Custom Blocks";
        }

        protected override ShaderID shaderID => ShaderID.SG_Lit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        // 1. The master stack shows the blocks.
        public override void GetActiveBlocks(ref TargetActiveBlockContext context)
        {
            base.GetActiveBlocks(ref context);
            foreach (var block in s_Blocks)
                context.AddBlock(block);
        }

        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader) => subShader.EditPasses(pass =>
        {
            if (pass.lightMode != "UniversalForwardOnly")
                return pass;

            // 2. This pass evaluates them. Other passes skip the nodes that only lead to these blocks.
            pass.validPixelBlocks = pass.validPixelBlocks.Concat(s_Blocks).ToArray();

            // 3. The HLSL reads them.
            pass.defines = pass.defines.With("TOON_CUSTOM_BLOCKS");
            return pass;
        });

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Lit + Custom Blocks Shader Graph", priority = MasterNodeMenu.Priority + 5)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<LitCustomBlocksSubTarget>(
            BlockFields.VertexDescription.Position,
            BlockFields.VertexDescription.Normal,
            BlockFields.VertexDescription.Tangent,
            BlockFields.SurfaceDescription.BaseColor,
            ToonBlockFields.SurfaceDescription.ShadeColor,
            ToonBlockFields.SurfaceDescription.ShadeThreshold,
            ToonBlockFields.SurfaceDescription.ShadeSoftness,
            BlockFields.SurfaceDescription.NormalTS,
            BlockFields.SurfaceDescription.Metallic,
            BlockFields.SurfaceDescription.Smoothness,
            BlockFields.SurfaceDescription.Emission,
            BlockFields.SurfaceDescription.Occlusion);
    }
}
#endif
