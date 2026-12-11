using System;
using System.CodeDom;
using System.Windows;
using EmptyKeys.UserInterface.Designer;

namespace EmptyKeys.UserInterface.Generator.Types.Controls
{
    /// <summary>
    /// Implements the generator of the hint bar
    /// </summary>
    /// <seealso cref="EmptyKeys.UserInterface.Generator.Types.ControlGeneratorType" />
    public class HintBarGeneratorType : ControlGeneratorType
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
                return typeof(HintBar);
            }
        }

        /// <summary>
        /// Generates code
        /// </summary>
        /// <param name="source">The dependence object</param>
        /// <param name="classType">Type of the class.</param>
        /// <param name="initMethod">The initialize method.</param>
        /// <param name="generateField"></param>
        /// <returns></returns>
        public override CodeExpression Generate(DependencyObject source, CodeTypeDeclaration classType, CodeMemberMethod initMethod, bool generateField)
        {
            CodeExpression fieldReference = base.Generate(source, classType, initMethod, generateField);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, HintBar.IsClickableProperty);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, HintBar.ShowKeyboardMouseHintsProperty);
            return fieldReference;
        }
    }
}
