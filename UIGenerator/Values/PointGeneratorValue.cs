using System;
using System.CodeDom;
using System.Windows;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements value generator for Point (PointF in the library), like RenderTransformOrigin in a setter.
    /// </summary>
    public class PointGeneratorValue : IGeneratorValue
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
                return typeof(Point);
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
            if (value == null)
            {
                return null;
            }

            Point point = (Point)value;
            return new CodeObjectCreateExpression("PointF", new CodePrimitiveExpression((float)point.X), new CodePrimitiveExpression((float)point.Y));
        }
    }
}
