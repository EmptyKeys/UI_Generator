using System;
using System.CodeDom;
using System.Collections;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements generator for the key-frame animations DoubleAnimationUsingKeyFrames (FloatAnimationUsingKeyFrames
    /// in the library), ColorAnimationUsingKeyFrames and ObjectAnimationUsingKeyFrames: their key frames with KeyTime,
    /// Value, the easing function of an easing key frame and the KeySpline of a spline key frame
    /// </summary>
    public class KeyFrameAnimationGeneratorValue : TimelineGeneratorValue
    {
        private readonly Type valueType;

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyFrameAnimationGeneratorValue"/> class.
        /// </summary>
        /// <param name="valueType">The WPF animation type.</param>
        public KeyFrameAnimationGeneratorValue(Type valueType)
        {
            this.valueType = valueType;
        }

        /// <summary>
        /// Gets the type of the value.
        /// </summary>
        /// <value>
        /// The type of the value.
        /// </value>
        public override Type ValueType
        {
            get
            {
                return valueType;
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
        public override CodeExpression Generate(CodeTypeDeclaration parentClass, CodeMemberMethod method, object value, string baseName, ResourceDictionary dictionary = null)
        {
            CodeExpression baseValue = base.Generate(parentClass, method, value, baseName, dictionary);
            IList keyFrames;
            bool isAdditive = false;
            DoubleAnimationUsingKeyFrames doubleAnimation = value as DoubleAnimationUsingKeyFrames;
            ColorAnimationUsingKeyFrames colorAnimation = value as ColorAnimationUsingKeyFrames;
            if (doubleAnimation != null)
            {
                keyFrames = doubleAnimation.KeyFrames;
                isAdditive = doubleAnimation.IsAdditive;
            }
            else if (colorAnimation != null)
            {
                keyFrames = colorAnimation.KeyFrames;
                isAdditive = colorAnimation.IsAdditive;
            }
            else
            {
                keyFrames = ((ObjectAnimationUsingKeyFrames)value).KeyFrames;
            }

            if (isAdditive)
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(baseValue, "IsAdditive"), new CodePrimitiveExpression(true)));
            }

            for (int i = 0; i < keyFrames.Count; i++)
            {
                GenerateKeyFrame(parentClass, method, baseValue, (IKeyFrame)keyFrames[i], baseName + "_KF" + i);
            }

            return baseValue;
        }

        private static void GenerateKeyFrame(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeExpression animation, IKeyFrame frame, string name)
        {
            string wpfTypeName = frame.GetType().Name;
            if (!IsSupported(wpfTypeName))
            {
                method.Statements.Add(new CodeSnippetStatement("#error Key frame type " + wpfTypeName + " is not supported"));
                return;
            }

            // the double key frames are float key frames in the library, like the animation
            string typeName = wpfTypeName.Replace("Double", "Float");
            method.Statements.Add(new CodeVariableDeclarationStatement(typeName, name, new CodeObjectCreateExpression(typeName)));
            CodeVariableReferenceExpression frameRef = new CodeVariableReferenceExpression(name);

            KeyTime keyTime = frame.KeyTime;
            CodeExpression keyTimeValue = null;
            switch (keyTime.Type)
            {
                case KeyTimeType.TimeSpan:
                    keyTimeValue = new CodeMethodInvokeExpression(new CodeTypeReferenceExpression("KeyTime"), "FromTimeSpan",
                        new CodeMethodInvokeExpression(new CodeTypeReferenceExpression("TimeSpan"), "FromMilliseconds",
                            new CodePrimitiveExpression(keyTime.TimeSpan.TotalMilliseconds)));
                    break;
                case KeyTimeType.Percent:
                    keyTimeValue = new CodeMethodInvokeExpression(new CodeTypeReferenceExpression("KeyTime"), "FromPercent",
                        new CodePrimitiveExpression(keyTime.Percent));
                    break;
                case KeyTimeType.Paced:
                    method.Statements.Add(new CodeSnippetStatement("#error KeyTime Paced of " + name + " is not supported"));
                    break;
            }

            if (keyTimeValue != null)
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(frameRef, "KeyTime"), keyTimeValue));
            }

            method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(frameRef, "Value"),
                GetFrameValue(parentClass, method, frame.Value, name)));

            EasingDoubleKeyFrame easingDouble = frame as EasingDoubleKeyFrame;
            EasingColorKeyFrame easingColor = frame as EasingColorKeyFrame;
            IEasingFunction easing = easingDouble != null ? easingDouble.EasingFunction : easingColor != null ? easingColor.EasingFunction : null;
            if (easing != null)
            {
                EasingFunctionBase easingFunction = easing as EasingFunctionBase;
                if (easingFunction != null)
                {
                    CodeComHelper.GenerateEasingFunction(method, frameRef, name, easingFunction);
                }
                else
                {
                    method.Statements.Add(new CodeSnippetStatement("#error Easing function " + easing.GetType().Name + " is not supported"));
                }
            }

            SplineDoubleKeyFrame splineDouble = frame as SplineDoubleKeyFrame;
            SplineColorKeyFrame splineColor = frame as SplineColorKeyFrame;
            KeySpline spline = splineDouble != null ? splineDouble.KeySpline : splineColor != null ? splineColor.KeySpline : null;
            if (spline != null && !(spline.ControlPoint1 == new Point(0, 0) && spline.ControlPoint2 == new Point(1, 1)))
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(frameRef, "KeySpline"),
                    new CodeObjectCreateExpression("KeySpline",
                        new CodePrimitiveExpression(spline.ControlPoint1.X),
                        new CodePrimitiveExpression(spline.ControlPoint1.Y),
                        new CodePrimitiveExpression(spline.ControlPoint2.X),
                        new CodePrimitiveExpression(spline.ControlPoint2.Y))));
            }

            method.Statements.Add(new CodeMethodInvokeExpression(animation, "KeyFrames.Add", frameRef));
        }

        private static bool IsSupported(string typeName)
        {
            switch (typeName)
            {
                case "DiscreteDoubleKeyFrame":
                case "LinearDoubleKeyFrame":
                case "EasingDoubleKeyFrame":
                case "SplineDoubleKeyFrame":
                case "DiscreteColorKeyFrame":
                case "LinearColorKeyFrame":
                case "EasingColorKeyFrame":
                case "SplineColorKeyFrame":
                case "DiscreteObjectKeyFrame":
                    return true;
                default:
                    return false;
            }
        }

        private static CodeExpression GetFrameValue(CodeTypeDeclaration parentClass, CodeMemberMethod method, object value, string name)
        {
            if (value is double)
            {
                // a double property is a float property in the library
                return new CodePrimitiveExpression((float)(double)value);
            }

            if (value is Color)
            {
                Color color = (Color)value;
                return new CodeObjectCreateExpression("ColorW",
                    new CodePrimitiveExpression(color.R),
                    new CodePrimitiveExpression(color.G),
                    new CodePrimitiveExpression(color.B),
                    new CodePrimitiveExpression(color.A));
            }

            // the value of an object key frame: an enum, a bool, a brush
            return CodeComHelper.GetValueExpression(parentClass, method, value, name + "_V");
        }
    }
}
