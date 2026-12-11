using System;
using System.Windows;
using System.Windows.Controls;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Implements the glyph of an input gesture for the designer and the generator: the library shows the gesture as
    /// an image of the resource "GamepadGlyph.*" or as a text ("Ctrl+S", "A").
    /// </summary>
    public class InputGestureGlyph : Control
    {
        private static readonly Type typeOfThis = typeof(InputGestureGlyph);

        /// <summary>
        /// The gesture property (an input gesture of the library, set by a binding)
        /// </summary>
        public static readonly DependencyProperty GestureProperty =
            DependencyProperty.Register("Gesture", typeof(object), typeOfThis, new FrameworkPropertyMetadata(null));

        /// <summary>
        /// The glyph text property (set by the control)
        /// </summary>
        public static readonly DependencyProperty GlyphTextProperty =
            DependencyProperty.Register("GlyphText", typeof(string), typeOfThis, new FrameworkPropertyMetadata(null));

        /// <summary>
        /// The glyph image property (set by the control)
        /// </summary>
        public static readonly DependencyProperty GlyphImageProperty =
            DependencyProperty.Register("GlyphImage", typeof(object), typeOfThis, new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the gesture.
        /// </summary>
        public object Gesture
        {
            get { return GetValue(GestureProperty); }
            set { SetValue(GestureProperty, value); }
        }

        /// <summary>
        /// Gets the text of the gesture.
        /// </summary>
        public string GlyphText
        {
            get { return (string)GetValue(GlyphTextProperty); }
        }

        /// <summary>
        /// Gets the image of the gesture.
        /// </summary>
        public object GlyphImage
        {
            get { return GetValue(GlyphImageProperty); }
        }
    }
}
