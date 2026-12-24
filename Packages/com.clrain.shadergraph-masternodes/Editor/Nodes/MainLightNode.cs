#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>The main light with shadows. Finds the shadow coordinate and shadow mask itself.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Main Light")]
    class MainLightNode : LightingNode
    {
        public MainLightNode()
        {
            synonyms = new[] { "directional", "sun" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(MainLight));

        static string MainLight(
            [Slot(0, Binding.WorldSpacePosition)] Vector3 PositionWS,
            [Slot(1, Binding.MeshUV1)] Vector2 LightmapUV,
            [Slot(2, Binding.None)] out Vector3 Direction,
            [Slot(3, Binding.None)] out Vector4 Color,
            [Slot(4, Binding.None)] out Vector1 DistanceAttenuation,
            [Slot(5, Binding.None)] out Vector1 ShadowAttenuation,
            [Slot(6, Binding.None)] out Vector1 LayerMatch)
        {
            Direction = default;
            Color = default;
            DistanceAttenuation = default;
            ShadowAttenuation = default;
            LayerMatch = default;

            return @"
{
    MasterNodes_MainLight(PositionWS, LightmapUV, Direction, Color, DistanceAttenuation, ShadowAttenuation, LayerMatch);
}";
        }
    }
}
#endif
