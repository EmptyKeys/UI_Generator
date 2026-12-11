using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EmptyKeys.UserInterface.Designer.Input;
using EmptyKeys.UserInterface.Generator.Values;

namespace EmptyKeys.UserInterface.Generator
{
    /// <summary>
    /// Implements resource dictionary generator
    /// </summary>
    public class ResourceDictionaryGenerator
    {
        private int uniqueId;

        /// <summary>
        /// Generates the specified dictionary.
        /// </summary>
        /// <param name="dictionary">The dictionary.</param>
        /// <param name="classType">Type of the class.</param>
        /// <param name="initMethod">The initialize method.</param>
        /// <param name="fieldReference">The field reference.</param>
        /// <param name="elemName">The element name.</param>
        public void Generate(ResourceDictionary dictionary, 
            CodeTypeDeclaration classType, CodeMemberMethod initMethod, CodeExpression fieldReference, string elemName)
        {
            foreach (var mergedDict in dictionary.MergedDictionaries)
            {
                string name = string.Empty;
                if (mergedDict.Source.IsAbsoluteUri)
                {
                    name = Path.GetFileNameWithoutExtension(mergedDict.Source.LocalPath);                    
                }
                else
                {
                    name = Path.GetFileNameWithoutExtension(mergedDict.Source.OriginalString);                    
                }

                if (string.IsNullOrEmpty(name))
                {
                    Console.WriteLine("Dictionary name not found.");
                    continue;
                }

                CodeMethodInvokeExpression addMergedDictionary = new CodeMethodInvokeExpression(
                        fieldReference, "MergedDictionaries.Add", new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(name), "Instance"));
                initMethod.Statements.Add(addMergedDictionary);
            }

            ValueGenerator valueGenerator = new ValueGenerator();
            List<object> keys = OrderInputMapsFirst(dictionary, dictionary.Keys.Cast<object>().OrderBy(k => k.ToString(), StringComparer.InvariantCulture).ToList());
            ResourceDictionary outerScope = CodeComHelper.ResourceScope;
            CodeExpression outerScopeExpression = CodeComHelper.ResourceScopeExpression;
            CodeComHelper.ResourceScope = dictionary;
            CodeComHelper.ResourceScopeExpression = fieldReference;
            try
            {
                foreach (var resourceKey in keys)
                {
                    object resourceValue = dictionary[resourceKey];

                    CodeComment comment = new CodeComment("Resource - [" + resourceKey.ToString() + "] " + resourceValue.GetType().Name);
                    initMethod.Statements.Add(new CodeCommentStatement(comment));

                    CodeExpression keyExpression = CodeComHelper.GetResourceKeyExpression(resourceKey);
                    CodeExpression valueExpression;
                    if (resourceValue is System.Windows.Controls.ContextMenu)
                    {
                        // the menu itself, its other uses refer to this resource (ValueGenerator)
                        TypeGenerator typeGenerator = new TypeGenerator();
                        valueExpression = typeGenerator.ProcessGenerators(resourceValue, classType, initMethod, false);
                    }
                    else if (resourceValue is InputMap)
                    {
                        // the map itself, its other uses refer to this resource (InputMapGeneratorValue)
                        valueExpression = InputMapGeneratorValue.GenerateMap(initMethod, (InputMap)resourceValue, elemName + "r_" + uniqueId, null);
                    }
                    else
                    {
                        valueExpression = valueGenerator.ProcessGenerators(classType, initMethod, resourceValue, elemName + "r_" + uniqueId, dictionary);
                    }

                    if (valueExpression != null)
                    {
                        CodeMethodInvokeExpression addResourceMethod = new CodeMethodInvokeExpression(fieldReference, "Add", keyExpression, valueExpression);
                        initMethod.Statements.Add(addResourceMethod);
                    }

                    uniqueId++;
                }
            }
            finally
            {
                CodeComHelper.ResourceScope = outerScope;
                CodeComHelper.ResourceScopeExpression = outerScopeExpression;
            }
        }

        // the input maps go in first, each after the map of the dictionary it is based on: a map is created from its
        // base map, and an inline map of a style can be based on a map of the dictionary
        private static List<object> OrderInputMapsFirst(ResourceDictionary dictionary, List<object> keys)
        {
            List<object> maps = keys.Where(k => dictionary[k] is InputMap).ToList();
            if (maps.Count == 0)
            {
                return keys;
            }

            List<object> ordered = new List<object>();
            HashSet<object> placed = new HashSet<object>();
            foreach (object key in maps)
            {
                PlaceMap(dictionary, maps, key, ordered, placed);
            }

            ordered.AddRange(keys.Where(k => !placed.Contains(k)));
            return ordered;
        }

        private static void PlaceMap(ResourceDictionary dictionary, List<object> maps, object key, List<object> ordered, HashSet<object> placed)
        {
            if (!placed.Add(key))
            {
                return;
            }

            InputMap basedOn = ((InputMap)dictionary[key]).BasedOn;
            object baseKey = basedOn == null ? null : maps.FirstOrDefault(k => ReferenceEquals(dictionary[k], basedOn));
            if (baseKey != null)
            {
                PlaceMap(dictionary, maps, baseKey, ordered, placed);
            }

            ordered.Add(key);
        }
    }
}
