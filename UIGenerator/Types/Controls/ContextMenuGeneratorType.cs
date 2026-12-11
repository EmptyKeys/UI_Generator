using System;
using System.CodeDom;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace EmptyKeys.UserInterface.Generator.Types.Controls
{
    /// <summary>
    /// Implements Context Menu control generator. StaysOpen and HasDropShadow are not generated: the menu closes on a
    /// press outside by itself and has no drop shadow.
    /// </summary>
    public class ContextMenuGeneratorType : ItemsControlGeneratorType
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
                return typeof(ContextMenu);
            }
        }

        /// <summary>
        /// Generates control fields
        /// </summary>
        /// <param name="source">The dependence object</param>
        /// <param name="classType">Type of the class.</param>
        /// <param name="initMethod">The initialize method.</param>
        /// <param name="generateField"></param>
        /// <returns></returns>
        public override CodeExpression Generate(DependencyObject source, CodeTypeDeclaration classType, CodeMemberMethod initMethod, bool generateField)
        {
            CodeExpression fieldReference = base.Generate(source, classType, initMethod, generateField);

            CodeComHelper.GenerateEnumField<PlacementMode>(initMethod, fieldReference, source, ContextMenu.PlacementProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(initMethod, fieldReference, source, ContextMenu.HorizontalOffsetProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(initMethod, fieldReference, source, ContextMenu.VerticalOffsetProperty);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, ContextMenu.IsOpenProperty);
            return fieldReference;
        }
    }
}
