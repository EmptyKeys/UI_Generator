using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace EmptyKeys.UserInterface.Generator.Types
{
    /// <summary>
    /// Implements Text Box control generator
    /// </summary>
    public class TextBoxGeneratorType : TextBoxBaseGeneratorType
    {
        /// <summary>
        /// Gets the type of the xaml.
        /// </summary>
        /// <value>
        /// The type of the xaml.
        /// </value>
        public override Type XamlType
        {
            get
            {
                return typeof(TextBox);
            }
        }

        /// <summary>
        /// Generates code
        /// </summary>
        /// <param name="source">The dependence object</param>
        /// <param name="classType">Type of the class.</param>
        /// <param name="initMethod">The initialize method.</param>
        /// <param name="generateField">if set to <c>true</c> [generate field].</param>
        /// <returns></returns>
        public override CodeExpression Generate(DependencyObject source, CodeTypeDeclaration classType, CodeMemberMethod initMethod, bool generateField)
        {
            CodeExpression fieldReference = base.Generate(source, classType, initMethod, generateField);

            TextBox textBox = source as TextBox;
            CodeComHelper.GenerateField<string>(initMethod, fieldReference, source, TextBox.TextProperty);
            CodeComHelper.GenerateField<int>(initMethod, fieldReference, source, TextBox.MaxLengthProperty);
            CodeComHelper.GenerateEnumField<TextWrapping>(initMethod, fieldReference, source, TextBox.TextWrappingProperty);
            CodeComHelper.GenerateField<int>(initMethod, fieldReference, source, TextBox.MinLinesProperty);
            CodeComHelper.GenerateField<int>(initMethod, fieldReference, source, TextBox.MaxLinesProperty);

            return fieldReference;
        }
    }
}
