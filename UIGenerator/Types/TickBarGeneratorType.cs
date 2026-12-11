using System;
using System.CodeDom;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Generator.Types
{
    /// <summary>
    /// Implements TickBar UI Generator
    /// </summary>
    public class TickBarGeneratorType : ElementGeneratorType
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
                return typeof(TickBar);
            }
        }

        /// <summary>
        /// Generates the specified source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="classType">Type of the class.</param>
        /// <param name="method">The method.</param>
        /// <param name="generateField">if set to <c>true</c> [generate field].</param>
        /// <returns></returns>
        public override CodeExpression Generate(DependencyObject source, CodeTypeDeclaration classType, CodeMemberMethod method, bool generateField)
        {
            CodeExpression fieldReference = base.Generate(source, classType, method, generateField);

            CodeComHelper.GenerateBrushField(method, fieldReference, source, TickBar.FillProperty);
            CodeComHelper.GenerateEnumField<TickBarPlacement>(method, fieldReference, source, TickBar.PlacementProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(method, fieldReference, source, TickBar.ReservedSpaceProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(method, fieldReference, source, TickBar.MinimumProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(method, fieldReference, source, TickBar.MaximumProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(method, fieldReference, source, TickBar.TickFrequencyProperty);
            CodeComHelper.GenerateField<bool>(method, fieldReference, source, TickBar.IsDirectionReversedProperty);
            GenerateTicks(method, fieldReference, source, TickBar.TicksProperty);

            return fieldReference;
        }

        /// <summary>
        /// Generates a FloatCollection with the values of a DoubleCollection property (Ticks of a Slider or a TickBar).
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        internal static void GenerateTicks(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            DoubleCollection ticks = source.ReadLocalValue(property) as DoubleCollection;
            if (ticks == null || ticks.Count == 0)
            {
                return;
            }

            CodeExpression[] values = ticks.Select(tick => (CodeExpression)new CodePrimitiveExpression((float)tick)).ToArray();
            CodeObjectCreateExpression collection = new CodeObjectCreateExpression("FloatCollection", new CodeArrayCreateExpression(typeof(float), values));
            method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), collection));
        }
    }
}
