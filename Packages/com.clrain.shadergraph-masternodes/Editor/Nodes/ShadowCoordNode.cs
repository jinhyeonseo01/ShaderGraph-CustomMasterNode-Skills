#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>The main light shadow map position, for Main Light Direct.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Shadow Coord")]
    class ShadowCoordNode : LightingNode
    {
        public ShadowCoordNode()
        {
            synonyms = new[] { "shadow map" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(ShadowCoord));

        static string ShadowCoord(
            [Slot(0, Binding.WorldSpacePosition)] Vector3 PositionWS,
            [Slot(1, Binding.None)] out Vector4 Coord)
        {
            Coord = default;

            return @"
{
    Coord = MasterNodes_ShadowCoord(PositionWS);
}";
        }
    }
}
#endif
