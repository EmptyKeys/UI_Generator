using System.Windows;

namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements fake InputBindingOptions class to support XAML designer: when a KeyBinding or a MouseBinding runs its
    /// command (the library's InputBinding.ActivateOn, HoldTime and IsRepeatEnabled).
    /// </summary>
    public static class InputBindingOptions
    {
        /// <summary>
        /// The activate on property
        /// </summary>
        public static readonly DependencyProperty ActivateOnProperty =
            DependencyProperty.RegisterAttached("ActivateOn", typeof(InputActivation), typeof(InputBindingOptions), new PropertyMetadata(InputActivation.Press));

        /// <summary>
        /// The hold time property (milliseconds)
        /// </summary>
        public static readonly DependencyProperty HoldTimeProperty =
            DependencyProperty.RegisterAttached("HoldTime", typeof(double), typeof(InputBindingOptions), new PropertyMetadata(500.0));

        /// <summary>
        /// The is repeat enabled property
        /// </summary>
        public static readonly DependencyProperty IsRepeatEnabledProperty =
            DependencyProperty.RegisterAttached("IsRepeatEnabled", typeof(bool), typeof(InputBindingOptions), new PropertyMetadata(false));

        /// <summary>
        /// Gets when the command runs.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <returns>When the command runs.</returns>
        public static InputActivation GetActivateOn(DependencyObject obj)
        {
            return (InputActivation)obj.GetValue(ActivateOnProperty);
        }

        /// <summary>
        /// Sets when the command runs.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <param name="value">When the command runs.</param>
        public static void SetActivateOn(DependencyObject obj, InputActivation value)
        {
            obj.SetValue(ActivateOnProperty, value);
        }

        /// <summary>
        /// Gets the hold time.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <returns>The hold time in milliseconds.</returns>
        public static double GetHoldTime(DependencyObject obj)
        {
            return (double)obj.GetValue(HoldTimeProperty);
        }

        /// <summary>
        /// Sets the hold time.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <param name="value">The hold time in milliseconds.</param>
        public static void SetHoldTime(DependencyObject obj, double value)
        {
            obj.SetValue(HoldTimeProperty, value);
        }

        /// <summary>
        /// Gets whether the command repeats while the button is held.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <returns>Whether it repeats.</returns>
        public static bool GetIsRepeatEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsRepeatEnabledProperty);
        }

        /// <summary>
        /// Sets whether the command repeats while the button is held.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <param name="value">Whether it repeats.</param>
        public static void SetIsRepeatEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(IsRepeatEnabledProperty, value);
        }
    }
}
