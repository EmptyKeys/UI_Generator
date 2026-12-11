using System.Windows;

namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements fake CommandHint class to support XAML designer: the element where the input of a button's hint
    /// starts (Source) and the gesture of its command the library finds (Gesture).
    /// </summary>
    public static class CommandHint
    {
        /// <summary>
        /// The source property
        /// </summary>
        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.RegisterAttached("Source", typeof(UIElement), typeof(CommandHint), new PropertyMetadata(null));

        /// <summary>
        /// The gesture property (set by the library)
        /// </summary>
        public static readonly DependencyProperty GestureProperty =
            DependencyProperty.RegisterAttached("Gesture", typeof(object), typeof(CommandHint), new PropertyMetadata(null));

        /// <summary>
        /// Gets the source.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <returns>The source.</returns>
        public static UIElement GetSource(DependencyObject obj)
        {
            return (UIElement)obj.GetValue(SourceProperty);
        }

        /// <summary>
        /// Sets the source.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <param name="value">The source.</param>
        public static void SetSource(DependencyObject obj, UIElement value)
        {
            obj.SetValue(SourceProperty, value);
        }

        /// <summary>
        /// Gets the gesture.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <returns>The gesture.</returns>
        public static object GetGesture(DependencyObject obj)
        {
            return obj.GetValue(GestureProperty);
        }
    }
}
