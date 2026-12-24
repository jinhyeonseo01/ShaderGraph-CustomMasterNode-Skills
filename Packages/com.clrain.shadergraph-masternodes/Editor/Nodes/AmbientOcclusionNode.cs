#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>Screen space ambient occlusion. Multiply direct light by Direct, and ambient light by Indirect.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Ambient Occlusion")]
    class AmbientOcclusionNode : LightingNode
    {
        public AmbientOcclusionNode()
        {
            synonyms = new[] { "ssao" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(AmbientOcclusion));

        static string AmbientOcclusion(
            [Slot(1, Binding.ScreenPosition)] Vector4 ScreenUV,
            [Slot(2, Binding.None)] out Vector1 Direct,
            [Slot(3, Binding.None)] out Vector1 Indirect)
        {
            Direct = default;
            Indirect = default;

            return @"
{
    MasterNodes_AmbientOcclusion(ScreenUV.xy, Direct, Indirect);
}";
        }
    }
}
#endif
