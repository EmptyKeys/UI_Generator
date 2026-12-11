using System.Windows;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Fake class for Slider designer features
    /// </summary>
    public static class Slider
    {
        /// <summary>
        /// The default value property: the value a right click on the slider resets Value to (NaN by default: a right
        /// click does nothing).
        /// </summary>
        public static readonly DependencyProperty DefaultValueProperty = DependencyProperty.RegisterAttached("DefaultValue", typeof(float), typeof(Slider),
                new FrameworkPropertyMetadata(float.NaN));

        /// <summary>
        /// Gets the default value.
        /// </summary>
        /// <param name="obj">The slider.</param>
        /// <returns></returns>
        public static float GetDefaultValue(DependencyObject obj)
        {
            return (float)obj.GetValue(DefaultValueProperty);
        }

        /// <summary>
        /// Sets the default value.
        /// </summary>
        /// <param name="obj">The slider.</param>
        /// <param name="value">The value.</param>
        public static void SetDefaultValue(DependencyObject obj, float value)
        {
            obj.SetValue(DefaultValueProperty, value);
        }
    }
}
