using System;
using System.Windows;
using System.Windows.Controls;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Implements one candidate of the list of candidates of an input method composition for the designer and the
    /// generator. The state the list of the library sets (IsHighlighted) is a property here so that styles and
    /// triggers can name it.
    /// </summary>
    public class CompositionCandidateItem : ContentControl
    {
        private static readonly Type typeOfThis = typeof(CompositionCandidateItem);

        /// <summary>
        /// The is highlighted property
        /// </summary>
        public static readonly DependencyProperty IsHighlightedProperty =
            DependencyProperty.Register("IsHighlighted", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether this candidate is the one the input method has selected.
        /// </summary>
        /// <value>
        /// <c>true</c> if this candidate is highlighted; otherwise, <c>false</c>.
        /// </value>
        public bool IsHighlighted
        {
            get { return (bool)GetValue(IsHighlightedProperty); }
            set { SetValue(IsHighlightedProperty, value); }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CompositionCandidateItem"/> class.
        /// </summary>
        public CompositionCandidateItem()
            : base()
        {
        }
    }
}
