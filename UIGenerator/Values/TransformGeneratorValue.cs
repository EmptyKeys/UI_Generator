using System;
using System.CodeDom;
using System.Windows;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements value generator for TranslateTransform, ScaleTransform, RotateTransform, SkewTransform,
    /// MatrixTransform and TransformGroup
    /// </summary>
    public class TransformGeneratorValue : IGeneratorValue
    {
        private readonly Type valueType;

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
                return valueType;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TransformGeneratorValue"/> class.
        /// </summary>
        /// <param name="valueType">The transform type.</param>
        public TransformGeneratorValue(Type valueType)
        {
            this.valueType = valueType;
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
            Transform transform = value as Transform;
            if (transform == null)
            {
                return null;
            }

            // the library has the same transform types
            string typeName = transform.GetType().Name;
            string variableName = baseName + "_t";
            method.Statements.Add(new CodeVariableDeclarationStatement(typeName, variableName, new CodeObjectCreateExpression(typeName)));
            CodeExpression valueExpression = new CodeVariableReferenceExpression(variableName);

            if (transform is TranslateTransform)
            {
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, TranslateTransform.XProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, TranslateTransform.YProperty);
            }
            else if (transform is ScaleTransform)
            {
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, ScaleTransform.ScaleXProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, ScaleTransform.ScaleYProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, ScaleTransform.CenterXProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, ScaleTransform.CenterYProperty);
            }
            else if (transform is RotateTransform)
            {
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, RotateTransform.AngleProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, RotateTransform.CenterXProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, RotateTransform.CenterYProperty);
            }
            else if (transform is SkewTransform)
            {
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, SkewTransform.AngleXProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, SkewTransform.AngleYProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, SkewTransform.CenterXProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, valueExpression, transform, SkewTransform.CenterYProperty);
            }
            else if (transform is TransformGroup)
            {
                TransformCollection children = ((TransformGroup)transform).Children;
                for (int i = 0; i < children.Count; i++)
                {
                    CodeExpression child = new ValueGenerator().ProcessGenerators(parentClass, method, children[i], variableName + "_" + i, dictionary);
                    method.Statements.Add(new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(valueExpression, "Children"), "Add", child));
                }
            }
            else if (transform is MatrixTransform)
            {
                if (CodeComHelper.IsValidForFieldGenerator(transform.ReadLocalValue(MatrixTransform.MatrixProperty)))
                {
                    Matrix matrix = ((MatrixTransform)transform).Matrix;
                    CodeObjectCreateExpression matrixValue = new CodeObjectCreateExpression("MatrixF",
                        new CodePrimitiveExpression((float)matrix.M11),
                        new CodePrimitiveExpression((float)matrix.M12),
                        new CodePrimitiveExpression((float)matrix.M21),
                        new CodePrimitiveExpression((float)matrix.M22),
                        new CodePrimitiveExpression((float)matrix.OffsetX),
                        new CodePrimitiveExpression((float)matrix.OffsetY));
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(valueExpression, "Matrix"), matrixValue));
                }
            }

            CodeComHelper.GenerateBindings(method, valueExpression, transform, variableName);
            return valueExpression;
        }
    }
}
