#if UNITY_6000_7_OR_NEWER
using System;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;
#if HAS_VFX_GRAPH
using UnityEditor.VFX;
#endif

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// A master node that starts from one of URP's own and changes the result. URP's SubTargets are sealed, so this
    /// class holds one instead of deriving from it: every call goes to <see cref="inner"/>, and
    /// <see cref="Modify"/> edits the SubShader it describes before Shader Graph writes any code.
    /// </summary>
    /// <remarks>
    /// Nothing of URP is copied, so new passes and fixes of URP arrive with the next package update.
    /// <para>
    /// Do not implement ILegacyTarget in a derived class. URP gives its own graphs of the old master node format to
    /// the first SubTarget that does, which would convert them to yours.
    /// </para>
    /// </remarks>
    abstract class WrapperSubTarget<TInner> : UniversalSubTarget
#if HAS_VFX_GRAPH
        , IRequireVFXContext
#endif
        where TInner : UniversalSubTarget, new()
    {
        static readonly GUID kWrapperSourceCodeGuid = new GUID("fa1a3d86e2284e0c83599b75e37e0ad0"); // WrapperSubTarget.cs

        // JsonData saves the inner SubTarget in the graph file as an object of its own, with all its settings.
        [SerializeField]
        JsonData<TInner> m_Inner = new TInner();

        /// <summary>The wrapped SubTarget. It always works on the same Target as this one.</summary>
        protected TInner inner
        {
            get
            {
                TInner value = m_Inner.value;
                value.target = target;
                return value;
            }
        }

        /// <summary>Changes the SubShader of <see cref="inner"/>. See <see cref="PassEditing"/> for the tools.</summary>
        protected abstract SubShaderDescriptor Modify(SubShaderDescriptor subShader);

        public override bool IsActive() => true;

        public override void Setup(ref TargetSetupContext context)
        {
            context.AddAssetDependency(kWrapperSourceCodeGuid, AssetCollection.Flags.SourceDependency);
            base.Setup(ref context);

            int first = context.subShaders.Count;
            inner.Setup(ref context);
            for (int i = first; i < context.subShaders.Count; i++)
                context.subShaders[i] = Modify(context.subShaders[i]);
        }

        public override void GetFields(ref TargetFieldContext context) => inner.GetFields(ref context);

        public override void GetActiveBlocks(ref TargetActiveBlockContext context) => inner.GetActiveBlocks(ref context);

        public override void GetPropertiesGUI(ref TargetPropertyGUIContext context, Action onChange, Action<string> registerUndo) =>
            inner.GetPropertiesGUI(ref context, onChange, registerUndo);

        public override void CollectShaderProperties(PropertyCollector collector, GenerationMode generationMode) =>
            inner.CollectShaderProperties(collector, generationMode);

        public override void ProcessPreviewMaterial(Material material) => inner.ProcessPreviewMaterial(material);

        public override object saveContext => inner.saveContext;

        internal override bool supportsStencilOverride => inner.supportsStencilOverride;

        internal override void OnAfterParentTargetDeserialized()
        {
            inner.OnAfterParentTargetDeserialized();
            ChangeVersion(latestVersion);
        }

#if HAS_VFX_GRAPH
        void IRequireVFXContext.ConfigureContextData(VFXContext context, VFXTaskCompiledData data)
        {
            ConfigureContextData(context, data);
            inner.ConfigureContextData(context, data);
        }
#endif
    }
}
#endif
