#if UNITY_6000_7_OR_NEWER
using System;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// URP's Lit with another lighting model. The fragment function is still the one of URP. Only the function that it
    /// calls to light the surface is replaced, see ShaderLibrary/LitToon.
    /// </summary>
    sealed class LitToonSubTarget : ForwardOnlyLitSubTarget
    {
        static readonly GUID kSourceCodeGuid = new GUID("bf196a70f2de47c5affd350ffdac948e"); // LitToonSubTarget.cs

        internal enum Shades { Two = 2, Three = 3, Four = 4 }

        [SerializeField]
        Shades m_Shades = Shades.Two;

        public LitToonSubTarget()
        {
            displayName = SampleName.Prefix + "Lit + Toon Lighting";
        }

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        protected override PassDescriptor ModifyForward(PassDescriptor pass)
        {
            pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", PackagePaths.ShaderLibrary + "LitToon/ForwardPass.hlsl");

            // A setting of the graph becomes a define, so it costs no variant.
            pass.defines = pass.defines.With("TOON_SHADES_" + (int)m_Shades);

            // Toon surfaces reflect no environment. Each keyword less halves the variants.
            pass.keywords = pass.keywords.Where(keyword => !keyword.referenceName.Contains("REFLECTION"));
            return pass;
        }

        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
        {
            base.GetPropertiesGUI(ref context, onChange, registerUndo);

            context.AddProperty("Shades", "The number of tones between shadow and light.", 0, new EnumField(Shades.Two) { value = m_Shades }, evt =>
            {
                if (Equals(m_Shades, evt.newValue))
                    return;

                registerUndo("Change Shades");
                m_Shades = (Shades)evt.newValue;
                onChange();
            });
        }

        [MenuItem(MasterNodeMenu.Path + SampleName.Prefix + "Lit + Toon Lighting Shader Graph", priority = MasterNodeMenu.Priority + 4)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<LitToonSubTarget>(
            BlockFields.VertexDescription.Position,
            BlockFields.VertexDescription.Normal,
            BlockFields.VertexDescription.Tangent,
            BlockFields.SurfaceDescription.BaseColor,
            BlockFields.SurfaceDescription.NormalTS,
            BlockFields.SurfaceDescription.Metallic,
            BlockFields.SurfaceDescription.Smoothness,
            BlockFields.SurfaceDescription.Emission,
            BlockFields.SurfaceDescription.Occlusion);
    }
}
#endif
