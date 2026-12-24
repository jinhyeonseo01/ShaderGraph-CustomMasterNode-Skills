#if UNITY_6000_7_OR_NEWER
using System.Text.RegularExpressions;
using UnityEditor.Graphing;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEditor.ShaderGraph.Drawing.Controls;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

namespace UnityEditor.ShaderGraph
{
    /// <summary>
    /// Chooses between two inputs by a shader keyword. The node declares the keyword itself, so the graph needs none on
    /// the Blackboard and it works in every master node. Use this for a node whose own code needs a keyword.
    /// </summary>
    [Title("Utility", "Logic", SampleName.Prefix + "Keyword Switch")]
    class KeywordSwitchNode : AbstractMaterialNode, IGeneratesBodyCode
    {
        const int k_On = 0, k_Off = 1, k_Out = 2;

        [SerializeField]
        string m_Keyword = "_MY_KEYWORD";

        [TextControl("Keyword")]
        public string keyword
        {
            get => m_Keyword;
            set
            {
                // Text that is not a valid HLSL name would break the shader.
                if (m_Keyword == value || value == null || !Regex.IsMatch(value, "^[A-Za-z_][A-Za-z0-9_]*$"))
                    return;
                m_Keyword = value;
                Dirty(ModificationScope.Graph);
            }
        }

        public KeywordSwitchNode()
        {
            name = SampleName.Prefix + "Keyword Switch";
            synonyms = new[] { "multi_compile", "variant", "branch" };
            UpdateNodeAfterDeserialization();
        }

        public override bool hasPreview => true;

        public sealed override void UpdateNodeAfterDeserialization()
        {
            AddSlot(new DynamicVectorMaterialSlot(k_On, "On", "On", SlotType.Input, Vector4.one));
            AddSlot(new DynamicVectorMaterialSlot(k_Off, "Off", "Off", SlotType.Input, Vector4.zero));
            AddSlot(new DynamicVectorMaterialSlot(k_Out, "Out", "Out", SlotType.Output, Vector4.zero));
            RemoveSlotsNameNotMatching(new[] { k_On, k_Off, k_Out });
        }

        // Shader Graph calls this for every node that a pass uses, so passes without the node get no extra variants. Two
        // nodes with the same keyword declare it once.
        public override void CollectShaderKeywords(KeywordCollector keywords, GenerationMode generationMode)
        {
            base.CollectShaderKeywords(keywords, generationMode);
            keywords.AddShaderKeyword(new ShaderKeyword(KeywordType.Boolean)
            {
                displayName = m_Keyword,
                overrideReferenceName = m_Keyword,
                keywordDefinition = KeywordDefinition.MultiCompile, // Scripts can switch it at run time, also in a build.
                keywordScope = KeywordScope.Global,
                IsShaderBuildSettingsCompatible = false,
            });
        }

        public void GenerateNodeCode(ShaderStringBuilder sb, GenerationMode generationMode)
        {
            string output = GetVariableNameForSlot(k_Out);
            sb.AppendLine($"#if defined({m_Keyword})");
            sb.AppendLine($"{FindOutputSlot<MaterialSlot>(k_Out).concreteValueType.ToShaderString(concretePrecision)} {output} = {GetSlotValue(k_On, generationMode)};");
            sb.AppendLine("#else");
            sb.AppendLine($"{FindOutputSlot<MaterialSlot>(k_Out).concreteValueType.ToShaderString(concretePrecision)} {output} = {GetSlotValue(k_Off, generationMode)};");
            sb.AppendLine("#endif");
        }
    }
}
#endif
