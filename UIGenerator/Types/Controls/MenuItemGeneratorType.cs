using System;
using System.CodeDom;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmptyKeys.UserInterface.Generator.Types.Controls
{
    /// <summary>
    /// Implements Menu Item control generator
    /// </summary>
    public class MenuItemGeneratorType : HeaderedItemsControlGeneratorType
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
                return typeof(MenuItem);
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
            MenuItem item = source as MenuItem;

            // a routed command by its static field, a bound command by its binding
            RoutedCommand command = item.Command as RoutedCommand;
            CodeExpression commandExpression = CodeComHelper.GetStaticCommandExpression(command);
            if (commandExpression != null)
            {
                initMethod.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(fieldReference, "Command"), commandExpression));
            }

            CodeComHelper.GenerateField<object>(initMethod, fieldReference, source, MenuItem.CommandParameterProperty);
            CodeComHelper.GenerateField<string>(initMethod, fieldReference, source, MenuItem.InputGestureTextProperty);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, MenuItem.IsCheckableProperty);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, MenuItem.IsCheckedProperty);
            CodeComHelper.GenerateField<bool>(initMethod, fieldReference, source, MenuItem.StaysOpenOnClickProperty);

            UIElement icon = item.Icon as UIElement;
            if (icon != null)
            {
                TypeGenerator iconGenerator = new TypeGenerator();
                CodeExpression iconExpr = iconGenerator.ProcessGenerators(icon, classType, initMethod, false);
                initMethod.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(fieldReference, "Icon"), iconExpr));
            }
            else if (item.Icon != null)
            {
                CodeComHelper.GenerateField<object>(initMethod, fieldReference, source, MenuItem.IconProperty);
            }

            return fieldReference;
        }
    }
}
