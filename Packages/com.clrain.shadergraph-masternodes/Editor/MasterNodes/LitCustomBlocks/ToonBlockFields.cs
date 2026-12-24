#if UNITY_6000_7_OR_NEWER
using UnityEditor.ShaderGraph;
using UnityEngine;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// Blocks for the master stack that neither Shader Graph nor URP has. Shader Graph finds them by the attribute. A
    /// master node still has to list them in GetActiveBlocks and in the passes that read them.
    /// </summary>
    static class ToonBlockFields
    {
        [GenerateBlocks(SampleName.Prefix + "Toon")]
        public struct SurfaceDescription
        {
            // The struct in the shader that gets a field for each block. It has to be this name.
            public static string name = "SurfaceDescription";

            // Graphs store the second argument, and the HLSL reads it as a field: surfaceDescription.ShadeColor.
            public static BlockFieldDescriptor ShadeColor = new(name, "ShadeColor", "Shade Color", "SURFACEDESCRIPTION_SHADECOLOR",
                new ColorControl(new Color(0.2f, 0.2f, 0.3f), false), ShaderStage.Fragment);

            public static BlockFieldDescriptor ShadeThreshold = new(name, "ShadeThreshold", "Shade Threshold", "SURFACEDESCRIPTION_SHADETHRESHOLD",
                new FloatControl(0.3f), ShaderStage.Fragment);

            public static BlockFieldDescriptor ShadeSoftness = new(name, "ShadeSoftness", "Shade Softness", "SURFACEDESCRIPTION_SHADESOFTNESS",
                new FloatControl(0.03f), ShaderStage.Fragment);
        }
    }
}
#endif
