#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>Ambient light from light probes or the environment. Ignores lightmaps and Adaptive Probe Volumes: use Baked GI for those.</summary>
    [Title("Input", "Lighting", SampleName.Prefix + "Ambient SampleSH")]
    class AmbientSampleSHNode : LightingNode
    {
        public AmbientSampleSHNode()
        {
            synonyms = new[] { "probe", "spherical harmonics" };
        }

        protected override MethodInfo GetFunctionToConvert() => Function(nameof(AmbientSampleSH));

        static string AmbientSampleSH(
            [Slot(0, Binding.WorldSpaceNormal)] Vector3 NormalWS,
            [Slot(1, Binding.None)] out Vector3 Ambient)
        {
            Ambient = default;

            return @"
{
    Ambient = MasterNodes_AmbientSH(NormalWS);
}";
        }
    }
}
#endif
