using System.Windows;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Fake class for TextBlock designer features
    /// </summary>
    public static class TextBlock
    {
        /// <summary>
        /// The is auto scale enabled property: text wider than the block is drawn smaller to fit its width (false by
        /// default). Inherited, a container sets it for the text blocks inside.
        /// </summary>
        public static readonly DependencyProperty IsAutoScaleEnabledProperty = DependencyProperty.RegisterAttached("IsAutoScaleEnabled", typeof(bool), typeof(TextBlock),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the is auto scale enabled.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static bool GetIsAutoScaleEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsAutoScaleEnabledProperty);
        }

        /// <summary>
        /// Sets the is auto scale enabled.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">if set to <c>true</c> [value].</param>
        public static void SetIsAutoScaleEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(IsAutoScaleEnabledProperty, value);
        }

        /// <summary>
        /// The auto scale minimum property: the smallest scale of auto scaled text (0.5 by default). Inherited.
        /// </summary>
        public static readonly DependencyProperty AutoScaleMinimumProperty = DependencyProperty.RegisterAttached("AutoScaleMinimum", typeof(float), typeof(TextBlock),
                new FrameworkPropertyMetadata(0.5f, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the auto scale minimum.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static float GetAutoScaleMinimum(DependencyObject obj)
        {
            return (float)obj.GetValue(AutoScaleMinimumProperty);
        }

        /// <summary>
        /// Sets the auto scale minimum.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The value.</param>
        public static void SetAutoScaleMinimum(DependencyObject obj, float value)
        {
            obj.SetValue(AutoScaleMinimumProperty, value);
        }
    }
}
