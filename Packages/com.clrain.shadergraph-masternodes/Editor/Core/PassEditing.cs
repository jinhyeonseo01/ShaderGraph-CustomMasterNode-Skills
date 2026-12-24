#if UNITY_6000_7_OR_NEWER
using System;
using System.IO;
using System.Linq;
using UnityEditor.ShaderGraph;

namespace UnityEditor.Rendering.Universal.ShaderGraph
{
    /// <summary>
    /// Edits the passes of an existing SubShader. The collections of a pass are often static fields of URP that other
    /// graphs share, so every method returns a new collection and leaves the original as it is.
    /// </summary>
    static class PassEditing
    {
        /// <summary>Replaces each pass by the result of <paramref name="edit"/>. Return null to remove a pass.</summary>
        public static SubShaderDescriptor EditPasses(this SubShaderDescriptor subShader, Func<PassDescriptor, PassDescriptor?> edit)
        {
            var passes = new PassCollection();
            foreach (var item in subShader.passes)
                if (edit(item.descriptor) is { } pass)
                    passes.Add(pass, item.fieldConditions);
            subShader.passes = passes;
            return subShader;
        }

        /// <summary>
        /// Swaps an HLSL file, for example the one that contains the fragment function. Throws if the pass does not
        /// include it, because a URP update that renames the file would otherwise silently undo the change.
        /// </summary>
        public static IncludeCollection Replace(this IncludeCollection includes, string fileName, string newPath)
        {
            var result = new IncludeCollection();
            bool found = false;
            foreach (var include in includes)
            {
                if (Path.GetFileName(include.path) == fileName)
                {
                    result.Add(newPath, include.location, include.fieldConditions, include.shouldIncludeWithPragmas);
                    found = true;
                }
                else
                    result.AddInternal(include.guid, include.path, include.location, include.fieldConditions, include.shouldIncludeWithPragmas);
            }
            if (!found)
                throw new InvalidOperationException($"The pass does not include {fileName}. Has this version of URP renamed it?");
            return result;
        }

        public static KeywordCollection With(this KeywordCollection keywords, params KeywordDescriptor[] added)
        {
            var result = new KeywordCollection();
            if (keywords != null) result.Add(keywords);
            foreach (var keyword in added) result.Add(keyword);
            return result;
        }

        public static KeywordCollection Without(this KeywordCollection keywords, params string[] referenceNames) =>
            keywords.Where(keyword => !referenceNames.Contains(keyword.referenceName));

        /// <summary>Keeps only the keywords for which <paramref name="condition"/> is true.</summary>
        public static KeywordCollection Where(this KeywordCollection keywords, Func<KeywordDescriptor, bool> condition)
        {
            var result = new KeywordCollection();
            foreach (var item in keywords)
                if (condition(item.descriptor))
                    result.Add(item.descriptor, item.fieldConditions);
            return result;
        }

        /// <summary>
        /// Drops what Lit needs to compute light. What stays are the keywords for the settings of the target and of
        /// the material, such as alpha clipping, and for fog.
        /// </summary>
        public static KeywordCollection WithoutLighting(this KeywordCollection keywords) => keywords.Where(keyword =>
            keyword.definition == KeywordDefinition.ShaderFeature && keyword.referenceName != "_SCREENSPACEREFLECTIONS_OFF" ||
            keyword.displayName == CoreKeywordDescriptors.LODFadeCrossFade.displayName ||
            keyword.displayName == CoreKeywordDescriptors.FogMode.displayName);

        /// <summary>Adds a plain "#define NAME 1".</summary>
        public static DefineCollection With(this DefineCollection defines, string name)
        {
            var result = defines == null ? new DefineCollection() : new DefineCollection(defines);
            result.Add(new KeywordDescriptor { displayName = name, referenceName = name, type = KeywordType.Boolean }, 1);
            return result;
        }
    }
}
#endif
