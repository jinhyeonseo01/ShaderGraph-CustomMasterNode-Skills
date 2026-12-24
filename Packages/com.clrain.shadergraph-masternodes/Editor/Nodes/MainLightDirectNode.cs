#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>The main light, with the shadow coordinate and shadow mask as inputs.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Main Light Direct")]
    class MainLightDirectNode : LightingNode
    {
        public MainLightDirectNode()
        {
            synonyms = new[] { "directional", "sun" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(MainLightDirect));

        static string MainLightDirect(
            [Slot(0, Binding.WorldSpacePosition)] Vector3 PositionWS,
            [Slot(1, Binding.None)] Vector4 ShadowCoord,
            [Slot(2, Binding.None, 1, 1, 1, 1)] Vector4 ShadowMask,
            [Slot(3, Binding.None)] out Vector3 Direction,
            [Slot(4, Binding.None)] out Vector4 Color,
            [Slot(5, Binding.None)] out Vector1 DistanceAttenuation,
            [Slot(6, Binding.None)] out Vector1 ShadowAttenuation,
            [Slot(7, Binding.None)] out Vector1 LayerMatch)
        {
            Direction = default;
            Color = default;
            DistanceAttenuation = default;
            ShadowAttenuation = default;
            LayerMatch = default;

            return @"
{
    MasterNodes_MainLightDirect(PositionWS, ShadowCoord, ShadowMask, Direction, Color, DistanceAttenuation, ShadowAttenuation, LayerMatch);
}";
        }
    }
}
#endif
