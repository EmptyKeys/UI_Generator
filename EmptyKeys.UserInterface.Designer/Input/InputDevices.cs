using System.Windows;

namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements fake InputDevices class to support XAML designer: the input device the player uses, inherited from
    /// the root, for triggers and bindings (<c>(eki:InputDevices.ActiveInputDevice)</c>).
    /// </summary>
    public static class InputDevices
    {
        /// <summary>
        /// The input device the player uses, inherited.
        /// </summary>
        public static readonly DependencyProperty ActiveInputDeviceProperty =
            DependencyProperty.RegisterAttached("ActiveInputDevice", typeof(InputDeviceType), typeof(InputDevices),
            new FrameworkPropertyMetadata(InputDeviceType.KeyboardMouse, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the input device.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <returns>The device.</returns>
        public static InputDeviceType GetActiveInputDevice(DependencyObject obj)
        {
            return (InputDeviceType)obj.GetValue(ActiveInputDeviceProperty);
        }

        /// <summary>
        /// Sets the input device of the element and its subtree.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <param name="value">The device.</param>
        public static void SetActiveInputDevice(DependencyObject obj, InputDeviceType value)
        {
            obj.SetValue(ActiveInputDeviceProperty, value);
        }
    }
}
