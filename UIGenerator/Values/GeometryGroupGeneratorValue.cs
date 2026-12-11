using System;
using System.CodeDom;
using System.Windows;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements value generator for GeometryGroup: its fill rule, its geometries and its transform.
    /// </summary>
    public class GeometryGroupGeneratorValue : IGeneratorValue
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
                return typeof(GeometryGroup);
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
            GeometryGroup group = value as GeometryGroup;
            if (group == null)
            {
                return null;
            }

            method.Statements.Add(new CodeVariableDeclarationStatement("GeometryGroup", baseName, new CodeObjectCreateExpression("GeometryGroup")));
            CodeExpression valueExpression = new CodeVariableReferenceExpression(baseName);
            CodeComHelper.GenerateEnumField<FillRule>(method, valueExpression, group, GeometryGroup.FillRuleProperty);
            for (int i = 0; i < group.Children.Count; i++)
            {
                CodeExpression child = new ValueGenerator().ProcessGenerators(parentClass, method, group.Children[i], baseName + "_" + i, dictionary);
                if (child != null)
                {
                    method.Statements.Add(new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(valueExpression, "Children"), "Add", child));
                }
            }

            GeometryGeneratorHelper.GenerateTransform(parentClass, method, valueExpression, group, baseName, dictionary);
            return valueExpression;
        }
    }
}
