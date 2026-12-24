#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>Black if the light does not share a rendering layer with the mesh.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Matching Light Layer")]
    class MatchingLightLayerNode : LightingNode
    {
        public MatchingLightLayerNode()
        {
            synonyms = new[] { "rendering layer" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(MatchingLightLayer));

        static string MatchingLightLayer(
            [Slot(0, Binding.None)] DynamicDimensionVector ColorIn,
            [Slot(1, Binding.None, 1, 1, 1, 1)] Vector1 LayerMatch,
            [Slot(2, Binding.None)] out DynamicDimensionVector ColorOut)
        {
            ColorOut = default;

            return @"
{
    ColorOut = ColorIn * step(0.5, LayerMatch);
}";
        }
    }
}
#endif
