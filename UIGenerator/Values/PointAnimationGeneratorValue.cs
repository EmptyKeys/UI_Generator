using System;
using System.CodeDom;
using System.Windows;
using System.Windows.Media.Animation;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements generator for PointAnimation (From, To and By as PointF)
    /// </summary>
    public class PointAnimationGeneratorValue : TimelineGeneratorValue
    {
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
                return typeof(PointAnimation);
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
            PointAnimation animation = value as PointAnimation;
            CodeComHelper.GeneratePointField(method, baseValue, animation, PointAnimation.FromProperty);
            CodeComHelper.GeneratePointField(method, baseValue, animation, PointAnimation.ToProperty);
            CodeComHelper.GeneratePointField(method, baseValue, animation, PointAnimation.ByProperty);
            CodeComHelper.GenerateField<bool>(method, baseValue, animation, PointAnimation.IsAdditiveProperty);

            if (animation.EasingFunction != null)
            {
                EasingFunctionBase easingFunc = animation.EasingFunction as EasingFunctionBase;
                CodeComHelper.GenerateEasingFunction(method, baseValue, baseName, easingFunc);
            }

            return baseValue;
        }
    }
}
