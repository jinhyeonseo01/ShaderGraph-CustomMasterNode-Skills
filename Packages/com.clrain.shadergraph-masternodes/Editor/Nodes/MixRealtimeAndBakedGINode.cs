#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>Removes the main light from the lightmap where it is in shadow. Only changes anything with Subtractive lighting.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Mix Realtime And BakedGI")]
    class MixRealtimeAndBakedGINode : LightingNode
    {
        public MixRealtimeAndBakedGINode()
        {
            synonyms = new[] { "subtractive" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(MixRealtimeAndBakedGIFunc));

        static string MixRealtimeAndBakedGIFunc(
            [Slot(0, Binding.None, 1, 1, 1, 1)] Vector1 ShadowAttenuation,
            [Slot(1, Binding.WorldSpaceNormal)] Vector3 NormalWS,
            [Slot(2, Binding.None)] Vector3 BakedGI,
            [Slot(3, Binding.None)] out Vector3 Result)
        {
            Result = default;

            return @"
{
    Result = MasterNodes_MixRealtimeAndBakedGI(ShadowAttenuation, NormalWS, BakedGI);
}";
        }
    }
}
#endif
