using System.Windows;

namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements fake InputHint class to support XAML designer: the label and the order of a KeyBinding or a
    /// MouseBinding in a hint bar (the library's InputBinding.HintText and HintOrder), the action of a control whose
    /// gesture an element shows (Action, Target and the Gesture the library finds), and whether the theme templates show
    /// the glyphs of the actions (ShowGlyphs, inherited), and whether the gestures of actions and button commands show
    /// for the keyboard and mouse (ShowKeyboardMouseGlyphs, inherited).
    /// </summary>
    public static class InputHint
    {
        /// <summary>
        /// The action property
        /// </summary>
        public static readonly DependencyProperty ActionProperty =
            DependencyProperty.RegisterAttached("Action", typeof(InputAction), typeof(InputHint), new PropertyMetadata(InputAction.Press));

        /// <summary>
        /// The target property
        /// </summary>
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.RegisterAttached("Target", typeof(UIElement), typeof(InputHint), new PropertyMetadata(null));

        /// <summary>
        /// The gesture property (set by the library)
        /// </summary>
        public static readonly DependencyProperty GestureProperty =
            DependencyProperty.RegisterAttached("Gesture", typeof(object), typeof(InputHint), new PropertyMetadata(null));

        /// <summary>
        /// The show glyphs property
        /// </summary>
        public static readonly DependencyProperty ShowGlyphsProperty =
            DependencyProperty.RegisterAttached("ShowGlyphs", typeof(bool), typeof(InputHint),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// The show keyboard mouse glyphs property
        /// </summary>
        public static readonly DependencyProperty ShowKeyboardMouseGlyphsProperty =
            DependencyProperty.RegisterAttached("ShowKeyboardMouseGlyphs", typeof(bool), typeof(InputHint),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the action.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <returns>The action.</returns>
        public static InputAction GetAction(DependencyObject obj)
        {
            return (InputAction)obj.GetValue(ActionProperty);
        }

        /// <summary>
        /// Sets the action.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <param name="value">The action.</param>
        public static void SetAction(DependencyObject obj, InputAction value)
        {
            obj.SetValue(ActionProperty, value);
        }

        /// <summary>
        /// Gets the target.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <returns>The control that takes the action.</returns>
        public static UIElement GetTarget(DependencyObject obj)
        {
            return (UIElement)obj.GetValue(TargetProperty);
        }

        /// <summary>
        /// Sets the target.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <param name="value">The control that takes the action.</param>
        public static void SetTarget(DependencyObject obj, UIElement value)
        {
            obj.SetValue(TargetProperty, value);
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

        /// <summary>
        /// Gets whether the glyphs show.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <returns>Whether the glyphs show.</returns>
        public static bool GetShowGlyphs(DependencyObject obj)
        {
            return (bool)obj.GetValue(ShowGlyphsProperty);
        }

        /// <summary>
        /// Sets whether the glyphs show.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <param name="value">Whether the glyphs show.</param>
        public static void SetShowGlyphs(DependencyObject obj, bool value)
        {
            obj.SetValue(ShowGlyphsProperty, value);
        }

        /// <summary>
        /// Gets whether the gestures show for the keyboard and mouse.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <returns>Whether the keyboard and mouse gestures show.</returns>
        public static bool GetShowKeyboardMouseGlyphs(DependencyObject obj)
        {
            return (bool)obj.GetValue(ShowKeyboardMouseGlyphsProperty);
        }

        /// <summary>
        /// Sets whether the gestures show for the keyboard and mouse.
        /// </summary>
        /// <param name="obj">The element.</param>
        /// <param name="value">Whether the keyboard and mouse gestures show.</param>
        public static void SetShowKeyboardMouseGlyphs(DependencyObject obj, bool value)
        {
            obj.SetValue(ShowKeyboardMouseGlyphsProperty, value);
        }

        /// <summary>
        /// The text property
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.RegisterAttached("Text", typeof(string), typeof(InputHint), new PropertyMetadata(null));

        /// <summary>
        /// The order property
        /// </summary>
        public static readonly DependencyProperty OrderProperty =
            DependencyProperty.RegisterAttached("Order", typeof(int), typeof(InputHint), new PropertyMetadata(0));

        /// <summary>
        /// Gets the label.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <returns>The label.</returns>
        public static string GetText(DependencyObject obj)
        {
            return (string)obj.GetValue(TextProperty);
        }

        /// <summary>
        /// Sets the label.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <param name="value">The label.</param>
        public static void SetText(DependencyObject obj, string value)
        {
            obj.SetValue(TextProperty, value);
        }

        /// <summary>
        /// Gets the order.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <returns>The order.</returns>
        public static int GetOrder(DependencyObject obj)
        {
            return (int)obj.GetValue(OrderProperty);
        }

        /// <summary>
        /// Sets the order.
        /// </summary>
        /// <param name="obj">The input binding.</param>
        /// <param name="value">The order.</param>
        public static void SetOrder(DependencyObject obj, int value)
        {
            obj.SetValue(OrderProperty, value);
        }
    }
}
