#if UNITY_6000_7_OR_NEWER
using UnityEditor.ShaderGraph;
using UnityEngine.Rendering;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>Shared by the Assets/Create menu items of the master nodes.</summary>
    static class MasterNodeMenu
    {
        public const string Path = "Assets/Create/Shader Graph/URP/";
        public const int Priority = CoreUtils.Priorities.assetsCreateShaderMenuPriority + 100;

        /// <summary>Creates a graph that uses the given SubTarget and starts with these blocks.</summary>
        public static void CreateGraph<TSubTarget>(params BlockFieldDescriptor[] blocks) where TSubTarget : UniversalSubTarget
        {
            var target = new UniversalTarget();
            target.TrySetActiveSubTarget(typeof(TSubTarget));
            GraphUtil.CreateNewGraphWithOutputs(new Target[] { target }, blocks);
        }
    }
}
#endif
