#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>The baked shadows of mixed lights, for Main Light Direct and Additional Light.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Shadow Mask")]
    class ShadowMaskNode : LightingNode
    {
        public ShadowMaskNode()
        {
            synonyms = new[] { "baked shadow" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(ShadowMask));

        static string ShadowMask(
            [Slot(0, Binding.MeshUV1)] Vector2 LightmapUV,
            [Slot(1, Binding.None)] out Vector4 Mask)
        {
            Mask = default;

            return @"
{
    Mask = MasterNodes_ShadowMask(LightmapUV);
}";
        }
    }
}
#endif
