using System;
using System.CodeDom;
using System.Windows;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements value generator for CombinedGeometry: its combine mode, its two geometries and its transform.
    /// </summary>
    public class CombinedGeometryGeneratorValue : IGeneratorValue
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
                return typeof(CombinedGeometry);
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
            CombinedGeometry combined = value as CombinedGeometry;
            if (combined == null)
            {
                return null;
            }

            method.Statements.Add(new CodeVariableDeclarationStatement("CombinedGeometry", baseName, new CodeObjectCreateExpression("CombinedGeometry")));
            CodeExpression valueExpression = new CodeVariableReferenceExpression(baseName);
            CodeComHelper.GenerateEnumField<GeometryCombineMode>(method, valueExpression, combined, CombinedGeometry.GeometryCombineModeProperty);
            GenerateGeometry(parentClass, method, valueExpression, combined.Geometry1, "Geometry1", baseName + "_1", dictionary);
            GenerateGeometry(parentClass, method, valueExpression, combined.Geometry2, "Geometry2", baseName + "_2", dictionary);
            GeometryGeneratorHelper.GenerateTransform(parentClass, method, valueExpression, combined, baseName, dictionary);
            if (combined.IsFrozen)
            {
                method.Statements.Add(new CodeMethodInvokeExpression(valueExpression, "Freeze"));
            }

            return valueExpression;
        }

        private static void GenerateGeometry(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeExpression target, Geometry geometry, string property, string name, ResourceDictionary dictionary)
        {
            // a geometry that is not set is the empty geometry in WPF, it adds nothing
            if (geometry == null || (geometry.IsFrozen && geometry.IsEmpty()))
            {
                return;
            }

            CodeExpression value = new ValueGenerator().ProcessGenerators(parentClass, method, geometry, name, dictionary);
            if (value != null)
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property), value));
            }
        }
    }
}
