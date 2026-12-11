using System;
using System.CodeDom;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace EmptyKeys.UserInterface.Generator.Types.Shapes
{
    /// <summary>
    /// Implements generator for Polyline: its points and fill rule
    /// </summary>
    public class PolylineGeneratorType : ShapeGeneratorType
    {
        /// <summary>
        /// Gets the type of the xaml.
        /// </summary>
        /// <value>
        /// The type of the xaml.
        /// </value>
        public override Type XamlType
        {
            get { return typeof(Polyline); }
        }

        /// <summary>
        /// Generates control fields
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="classType">Type of the class.</param>
        /// <param name="method">The initialize method.</param>
        /// <param name="generateField">if set to <c>true</c> [generate field].</param>
        /// <returns></returns>
        public override CodeExpression Generate(DependencyObject source, CodeTypeDeclaration classType, CodeMemberMethod method, bool generateField)
        {
            CodeExpression fieldReference = base.Generate(source, classType, method, generateField);
            Polyline shape = (Polyline)source;
            CodeComHelper.GenerateEnumField<FillRule>(method, fieldReference, source, Polyline.FillRuleProperty);
            if (CodeComHelper.IsValidForFieldGenerator(source.ReadLocalValue(Polyline.PointsProperty)) && shape.Points != null && shape.Points.Count > 0)
            {
                CodeExpression[] points = shape.Points.Select(p => (CodeExpression)new CodeObjectCreateExpression("PointF",
                    new CodePrimitiveExpression((float)p.X), new CodePrimitiveExpression((float)p.Y))).ToArray();
                method.Statements.Add(new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(fieldReference, "Points"), "AddRange",
                    new CodeArrayCreateExpression("PointF", points)));
            }

            return fieldReference;
        }
    }
}
