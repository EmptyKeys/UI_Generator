using System;
using System.CodeDom;
using System.Windows;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements generator for CornerRadius value
    /// </summary>
    public class CornerRadiusGeneratorValue : IGeneratorValue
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
                return typeof(CornerRadius);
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

            return CreateExpression((CornerRadius)value);
        }

        /// <summary>
        /// Creates the constructor call of a corner radius: one argument when all corners are the same.
        /// </summary>
        /// <param name="radius">The corner radius.</param>
        /// <returns></returns>
        public static CodeExpression CreateExpression(CornerRadius radius)
        {
            if (radius.TopLeft == radius.TopRight && radius.TopRight == radius.BottomRight && radius.BottomRight == radius.BottomLeft)
            {
                return new CodeObjectCreateExpression("CornerRadius", new CodePrimitiveExpression((float)radius.TopLeft));
            }

            return new CodeObjectCreateExpression(
                "CornerRadius",
                new CodePrimitiveExpression((float)radius.TopLeft),
                new CodePrimitiveExpression((float)radius.TopRight),
                new CodePrimitiveExpression((float)radius.BottomRight),
                new CodePrimitiveExpression((float)radius.BottomLeft));
        }
    }
}
