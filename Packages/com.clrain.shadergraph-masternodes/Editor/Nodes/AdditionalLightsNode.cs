#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>The sum of all additional lights, with shadows and light layers, in every rendering path.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Additional Lights")]
    class AdditionalLightsNode : LightingNode
    {
        public AdditionalLightsNode()
        {
            synonyms = new[] { "point", "spot", "forward+" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(AdditionalLights));

        static string AdditionalLights(
            [Slot(0, Binding.WorldSpacePosition)] Vector3 PositionWS,
            [Slot(1, Binding.WorldSpaceNormal)] Vector3 NormalWS,
            [Slot(2, Binding.WorldSpaceViewDirection)] Vector3 ViewDirectionWS,
            [Slot(3, Binding.None, 0.5f, 0.5f, 0.5f, 0.5f)] Vector1 Smoothness,
            [Slot(4, Binding.None, 1, 1, 1, 1)] Vector4 ShadowMask,
            [Slot(5, Binding.None)] out Vector3 Diffuse,
            [Slot(6, Binding.None)] out Vector3 Specular)
        {
            Diffuse = default;
            Specular = default;

            return @"
{
    MasterNodes_AdditionalLights(PositionWS, NormalWS, ViewDirectionWS, Smoothness, ShadowMask, Diffuse, Specular);
}";
        }
    }
}
#endif
