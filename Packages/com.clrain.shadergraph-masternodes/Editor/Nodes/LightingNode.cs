#if UNITY_6000_7_OR_NEWER
using System.Reflection;
using UnityEditor.Rendering.Universal.ShaderGraph;

namespace UnityEditor.ShaderGraph
{
    /// <summary>
    /// Base of the lighting nodes. The parameters of the function returned by <see cref="GetFunctionToConvert"/>
    /// become the ports of the node, and the string it returns becomes the body of the generated HLSL function.
    /// The bodies only call ShaderLibrary/LightingNodes.hlsl, which this class adds to the shader once.
    /// </summary>
    /// <remarks>
    /// Saved graphs find a node by its class name and an edge by its slot id. Keep both when changing a node.
    /// </remarks>
    abstract class LightingNode : CodeFunctionNode
    {
        const string k_Library = PackagePaths.ShaderLibrary + "LightingNodes.hlsl";

        public override bool hasPreview => false;

        protected LightingNode() => UseTitleAsName();

        // Graphs store the name of each node. This gives the current one to graphs that were saved with another.
        public override void OnAfterDeserialize(string json)
        {
            base.OnAfterDeserialize(json);
            UseTitleAsName();
        }

        void UseTitleAsName() => name = GetType().GetCustomAttribute<TitleAttribute>().title[^1];

        protected MethodInfo Function(string name) =>
            GetType().GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic);

        public override void GenerateNodeFunction(FunctionRegistry registry, GenerationMode generationMode)
        {
            registry.RequiresIncludePath(k_Library);
            base.GenerateNodeFunction(registry, generationMode);
        }
    }
}
#endif
