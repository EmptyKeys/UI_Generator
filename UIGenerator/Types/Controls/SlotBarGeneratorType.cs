using System;
using System.CodeDom;
using System.Windows;
using EmptyKeys.UserInterface.Designer;

namespace EmptyKeys.UserInterface.Generator.Types.Controls
{
    /// <summary>
    /// Implements Slot Bar generator
    /// </summary>
    /// <seealso cref="EmptyKeys.UserInterface.Generator.Types.ItemsControlGeneratorType" />
    public class SlotBarGeneratorType : ItemsControlGeneratorType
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
                return typeof(SlotBar);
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

            // the commands, key texts and page labels come from bindings
            CodeComHelper.GenerateField<int>(initMethod, fieldReference, source, SlotBar.SelectedIndexProperty);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, SlotBar.ShowSlotKeysProperty);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, SlotBar.DelaySlotCommandProperty);
            CodeComHelper.GenerateField<string>(initMethod, fieldReference, source, SlotBar.TitleProperty);
            CodeComHelper.GenerateField<int>(initMethod, fieldReference, source, SlotBar.CurrentPageProperty);
            CodeComHelper.GenerateField<float>(initMethod, fieldReference, source, SlotBar.BlinkDurationProperty);

            return fieldReference;
        }
    }
}
