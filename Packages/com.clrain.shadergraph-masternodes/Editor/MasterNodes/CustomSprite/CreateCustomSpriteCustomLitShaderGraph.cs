#if UNITY_6000_7_OR_NEWER
using UnityEditor.ShaderGraph;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    static class CreateCustomSpriteCustomLitShaderGraph
    {
        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Sprite Custom Lit Shader Graph", priority = MasterNodeMenu.Priority + 4)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<UniversalCustomSpriteCustomLitSubTarget>(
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
