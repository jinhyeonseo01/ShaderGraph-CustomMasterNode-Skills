#if UNITY_6000_7_OR_NEWER
namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// Asset paths of this package. They are constants because the package always lives at
    /// Packages/&lt;name&gt;, whether the repository is opened directly or installed through UPM.
    /// </summary>
    /// <remarks>
    /// PackageInfo.FindForAssembly cannot be used here: the .asmref compiles this code into URP's
    /// editor assembly, so it would return the URP package.
    /// </remarks>
    static class PackagePaths
    {
        public const string Root = "Packages/com.clrain.shadergraph-masternodes/";
        public const string ShaderLibrary = Root + "ShaderLibrary/";
    }
}
#endif
