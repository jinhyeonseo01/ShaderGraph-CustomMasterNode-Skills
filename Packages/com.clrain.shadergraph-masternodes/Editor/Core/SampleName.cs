#if UNITY_6000_7_OR_NEWER
namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>Marks everything this package adds to the menus, so that it stands apart from what URP ships.</summary>
    static class SampleName
    {
        public const string Prefix = "CustomMasterNode - ";
    }
}
#endif
