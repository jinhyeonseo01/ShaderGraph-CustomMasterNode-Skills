#if UNITY_6000_7_OR_NEWER
using System;
using UnityEditor.ShaderGraph;
using UnityEngine.UIElements;
using static Unity.Rendering.Universal.ShaderUtils;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// URP's Lit for surfaces that compute their own light. Deferred lights whatever is in the GBuffer in the way of
    /// Lit, so these surfaces must stay out of it: they are drawn by their forward pass in every rendering path.
    /// </summary>
    abstract class ForwardOnlyLitSubTarget : WrapperSubTarget<UniversalLitSubTarget>
    {
        static readonly UnityEngine.GUID kForwardOnlySourceCodeGuid = new UnityEngine.GUID("ca9eaadee822429da7d153413d3ac2b0"); // ForwardOnlyLitSubTarget.cs

        // The material inspector and keyword setup of Lit, because the shader has the keywords of Lit.
        protected override ShaderID shaderID => ShaderID.SG_Lit;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kForwardOnlySourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);
        }

        /// <summary>Changes the pass that draws the color.</summary>
        protected abstract PassDescriptor ModifyForward(PassDescriptor pass);

        /// <summary>Changes the pass that writes depth and normals, which screen space effects such as SSAO read.</summary>
        protected virtual PassDescriptor ModifyDepthNormals(PassDescriptor pass) => pass;

        protected sealed override SubShaderDescriptor Modify(SubShaderDescriptor subShader)
        {
            subShader.customTags = subShader.customTags.Replace(UniversalTarget.kLitMaterialTypeTag, UniversalTarget.kUnlitMaterialTypeTag);

            return subShader.EditPasses(pass =>
            {
                switch (pass.lightMode)
                {
                    case "UniversalForward":
                    case "UniversalForwardOnly":
                        // Deferred draws ForwardOnly as well, next to the GBuffer.
                        pass.lightMode = "UniversalForwardOnly";
                        return ModifyForward(pass);

                    case "UniversalGBuffer":
                        return null;

                    case "DepthNormals":
                        // Objects outside the GBuffer need the ForwardOnly name here as well, or Deferred skips them.
                        pass.displayName = "DepthNormalsOnly";
                        pass.referenceName = "SHADERPASS_DEPTHNORMALSONLY";
                        pass.lightMode = "DepthNormalsOnly";
                        return ModifyDepthNormals(pass);

                    default:
                        return pass;
                }
            });
        }

        // Lit's settings without those that only its own lighting reads.
        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo)
        {
            target.AddDefaultMaterialOverrideGUI(ref context, onChange, registerUndo);
            target.AddDefaultSurfacePropertiesGUI(ref context, onChange, registerUndo, showReceiveShadows: true);

            context.AddProperty("Fragment Normal Space", new EnumField(NormalDropOffSpace.Tangent) { value = inner.normalDropOffSpace }, evt =>
            {
                if (Equals(inner.normalDropOffSpace, evt.newValue))
                    return;

                registerUndo("Change Fragment Normal Space");
                inner.normalDropOffSpace = (NormalDropOffSpace)evt.newValue;
                onChange();
            });
        }
    }
}
#endif
