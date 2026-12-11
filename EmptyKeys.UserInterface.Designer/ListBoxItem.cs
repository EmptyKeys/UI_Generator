using System.Windows;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Designer helper class for the list box item properties of the library: the frame the focused item draws over
    /// its content (the cursor of the list, apart from the selection).
    /// </summary>
    public static class ListBoxItem
    {
        /// <summary>
        /// The focus border brush property: the brush of the frame of the focused item; a solid color brush, null for
        /// no frame.
        /// </summary>
        public static readonly DependencyProperty FocusBorderBrushProperty =
            DependencyProperty.RegisterAttached("FocusBorderBrush", typeof(Brush), typeof(ListBoxItem),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets the focus border brush.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns>The brush.</returns>
        public static Brush GetFocusBorderBrush(DependencyObject obj)
        {
            return (Brush)obj.GetValue(FocusBorderBrushProperty);
        }

        /// <summary>
        /// Sets the focus border brush.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The brush.</param>
        public static void SetFocusBorderBrush(DependencyObject obj, Brush value)
        {
            obj.SetValue(FocusBorderBrushProperty, value);
        }

        /// <summary>
        /// The focus border thickness property: the thickness of the frame of the focused item, inside the item and
        /// not in its layout.
        /// </summary>
        public static readonly DependencyProperty FocusBorderThicknessProperty =
            DependencyProperty.RegisterAttached("FocusBorderThickness", typeof(Thickness), typeof(ListBoxItem),
                new FrameworkPropertyMetadata(new Thickness(2)));

        /// <summary>
        /// Gets the focus border thickness.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns>The thickness.</returns>
        public static Thickness GetFocusBorderThickness(DependencyObject obj)
        {
            return (Thickness)obj.GetValue(FocusBorderThicknessProperty);
        }

        /// <summary>
        /// Sets the focus border thickness.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The thickness.</param>
        public static void SetFocusBorderThickness(DependencyObject obj, Thickness value)
        {
            obj.SetValue(FocusBorderThicknessProperty, value);
        }
    }
}
