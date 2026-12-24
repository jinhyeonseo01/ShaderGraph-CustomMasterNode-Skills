#if UNITY_6000_7_OR_NEWER
using UnityEngine;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// The material inspector of Lit + Outline Pass. The one of Shader Graph only lists properties of the Blackboard,
    /// so properties that a master node adds need an inspector that draws them.
    /// </summary>
    class LitOutlineGUI : ShaderGraphLitGUI
    {
        MaterialProperty m_Color, m_Width;

        public override void FindProperties(MaterialProperty[] properties)
        {
            base.FindProperties(properties);
            m_Color = FindProperty(LitOutlineSubTarget.ColorProperty, properties, false);
            m_Width = FindProperty(LitOutlineSubTarget.WidthProperty, properties, false);
        }

        public override void DrawSurfaceInputs(Material material)
        {
            base.DrawSurfaceInputs(material);
            if (m_Color != null) materialEditor.ShaderProperty(m_Color, m_Color.displayName);
            if (m_Width != null) materialEditor.ShaderProperty(m_Width, new GUIContent(m_Width.displayName, "In pixels, at a screen height of 1080."));
        }
    }
}
#endif
