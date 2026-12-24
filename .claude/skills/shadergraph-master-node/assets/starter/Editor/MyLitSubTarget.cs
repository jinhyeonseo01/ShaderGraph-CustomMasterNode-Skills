#if UNITY_6000_7_OR_NEWER
using System;
using UnityEditor;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UIElements;
using static Unity.Rendering.Universal.ShaderUtils;

namespace MyProject.MasterNodes
{
    /// <summary>URP's Lit with a fragment function that can change the surface before it is lit.</summary>
    sealed class MyLitSubTarget : WrapperSubTarget<UniversalLitSubTarget>
    {
        // The GUID in MyLitSubTarget.cs.meta. Graphs are rebuilt when this file changes.
        static readonly UnityEngine.GUID kSourceCodeGuid = new UnityEngine.GUID("3964c02d0d724ab2ba43bdcba4e2003b");

        const string k_ForwardPass = "Assets/MyMasterNodes/ShaderLibrary/MyForwardPass.hlsl";

        [SerializeField]
        bool m_Tint = true;

        public MyLitSubTarget()
        {
            displayName = "My Lit"; // The name in Graph Inspector > Universal > Material.
        }

        // Which material inspector and keyword setup URP uses.
        protected override ShaderID shaderID => ShaderID.SG_Lit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        // The one place that differs from URP's Lit.
        protected override SubShaderDescriptor Modify(SubShaderDescriptor subShader) => subShader.EditPasses(pass =>
        {
            // Forward and Forward+. For Deferred, change UniversalGBuffer as well, or derive from ForwardOnlyLitSubTarget.
            if (pass.lightMode is not ("UniversalForward" or "UniversalForwardOnly"))
                return pass;

            pass.includes = pass.includes.Replace("PBRForwardPass.hlsl", k_ForwardPass);
            if (m_Tint)
                pass.defines = pass.defines.With("MY_LIT_TINT");
            return pass;
        });

        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
        {
            base.GetPropertiesGUI(ref context, onChange, registerUndo);
            context.AddProperty("Tint", "Turns on the example in MyForwardPass.hlsl.", 0, new Toggle { value = m_Tint }, evt =>
            {
                if (Equals(m_Tint, evt.newValue))
                    return;

                registerUndo("Change Tint");
                m_Tint = evt.newValue;
                onChange();
            });
        }

        [MenuItem(MasterNodeMenu.Path + "My Lit Shader Graph", priority = MasterNodeMenu.Priority + 20)]
        static void CreateGraph() => MasterNodeMenu.CreateGraph<MyLitSubTarget>(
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
