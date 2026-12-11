using System;
using System.Windows;
using System.Windows.Controls;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Implements the hint bar for the designer and the generator: the library shows the labelled gestures the
    /// player can use now ("[A] Select  [B] Back").
    /// </summary>
    public class HintBar : Control
    {
        private static readonly Type typeOfThis = typeof(HintBar);

        /// <summary>
        /// The is clickable property
        /// </summary>
        public static readonly DependencyProperty IsClickableProperty =
            DependencyProperty.Register("IsClickable", typeof(bool), typeOfThis, new FrameworkPropertyMetadata(true));

        /// <summary>
        /// The show keyboard mouse hints property
        /// </summary>
        public static readonly DependencyProperty ShowKeyboardMouseHintsProperty =
            DependencyProperty.Register("ShowKeyboardMouseHints", typeof(bool), typeOfThis, new FrameworkPropertyMetadata(true));

        /// <summary>
        /// The has hints property (set by the bar)
        /// </summary>
        public static readonly DependencyProperty HasHintsProperty =
            DependencyProperty.Register("HasHints", typeof(bool), typeOfThis, new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether a click on a hint runs its command.
        /// </summary>
        public bool IsClickable
        {
            get { return (bool)GetValue(IsClickableProperty); }
            set { SetValue(IsClickableProperty, value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the bar shows hints when the player uses the keyboard and mouse.
        /// </summary>
        public bool ShowKeyboardMouseHints
        {
            get { return (bool)GetValue(ShowKeyboardMouseHintsProperty); }
            set { SetValue(ShowKeyboardMouseHintsProperty, value); }
        }

        /// <summary>
        /// Gets a value indicating whether the bar has hints.
        /// </summary>
        public bool HasHints
        {
            get { return (bool)GetValue(HasHintsProperty); }
        }
    }
}
