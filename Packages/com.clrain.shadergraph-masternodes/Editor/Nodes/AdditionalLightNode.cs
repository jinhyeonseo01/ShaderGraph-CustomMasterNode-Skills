#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>One of the additional lights that reach this pixel, black if there are fewer. To add up all of them, use Additional Lights.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Additional Light")]
    class AdditionalLightNode : LightingNode
    {
        public AdditionalLightNode()
        {
            synonyms = new[] { "point", "spot" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(AdditionalLight));

        static string AdditionalLight(
            [Slot(0, Binding.None)] Vector1 Index,
            [Slot(1, Binding.WorldSpacePosition)] Vector3 PositionWS,
            [Slot(3, Binding.None, 1, 1, 1, 1)] Vector4 ShadowMask,
            [Slot(4, Binding.None)] out Vector3 Direction,
            [Slot(5, Binding.None)] out Vector4 Color,
            [Slot(6, Binding.None)] out Vector1 DistanceAttenuation,
            [Slot(7, Binding.None)] out Vector1 ShadowAttenuation,
            [Slot(8, Binding.None)] out Vector1 LayerMatch)
        {
            Direction = default;
            Color = default;
            DistanceAttenuation = default;
            ShadowAttenuation = default;
            LayerMatch = default;

            return @"
{
    MasterNodes_AdditionalLight(Index, PositionWS, ShadowMask, Direction, Color, DistanceAttenuation, ShadowAttenuation, LayerMatch);
}";
        }
    }
}
#endif
