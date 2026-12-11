using System;
using System.CodeDom;
using System.Windows;
using System.Windows.Media.Animation;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements value generator for Storyboard (a storyboard resource)
    /// </summary>
    public class StoryboardGeneratorValue : IGeneratorValue
    {
        /// <summary>
        /// Gets the type of the value.
        /// </summary>
        /// <value>
        /// The type of the value.
        /// </value>
        public Type ValueType
        {
            get
            {
                return typeof(Storyboard);
            }
        }

        /// <summary>
        /// Generates code for value
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="value">The value.</param>
        /// <param name="baseName">Name of the base.</param>
        /// <param name="dictionary">The dictionary.</param>
        /// <returns></returns>
        public CodeExpression Generate(CodeTypeDeclaration parentClass, CodeMemberMethod method, object value, string baseName, ResourceDictionary dictionary = null)
        {
            // a resource has no target type, the owners of the animated properties are found from their names
            return CodeComHelper.GenerateStoryboardValue(parentClass, method, (Storyboard)value, baseName + "_sb", null);
        }
    }
}
