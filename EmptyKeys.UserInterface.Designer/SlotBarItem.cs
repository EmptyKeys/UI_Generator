using System;
using System.Windows;
using System.Windows.Controls;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Implements one slot of a slot bar for the designer and the generator. The states the bar of the library sets
    /// (KeyText, IsSelected, IsCurrent, IsBlinking, IsDragOver) are properties here so that styles and triggers can
    /// name them.
    /// </summary>
    public class SlotBarItem : ContentControl
    {
        private static readonly Type typeOfThis = typeof(SlotBarItem);

        /// <summary>
        /// The key text property
        /// </summary>
        public static readonly DependencyProperty KeyTextProperty =
            DependencyProperty.Register("KeyText", typeof(string), typeOfThis,
            new FrameworkPropertyMetadata(string.Empty));

        /// <summary>
        /// Gets or sets the text of the key that uses the slot.
        /// </summary>
        /// <value>
        /// The key text.
        /// </value>
        public string KeyText
        {
            get { return (string)GetValue(KeyTextProperty); }
            set { SetValue(KeyTextProperty, value); }
        }

        /// <summary>
        /// The is selected property
        /// </summary>
        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register("IsSelected", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether this slot is the selected slot of the bar.
        /// </summary>
        /// <value>
        /// <c>true</c> if this slot is selected; otherwise, <c>false</c>.
        /// </value>
        public bool IsSelected
        {
            get { return (bool)GetValue(IsSelectedProperty); }
            set { SetValue(IsSelectedProperty, value); }
        }

        /// <summary>
        /// The is current property
        /// </summary>
        public static readonly DependencyProperty IsCurrentProperty =
            DependencyProperty.Register("IsCurrent", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether this slot is the current slot of the focused bar.
        /// </summary>
        /// <value>
        /// <c>true</c> if this slot is current; otherwise, <c>false</c>.
        /// </value>
        public bool IsCurrent
        {
            get { return (bool)GetValue(IsCurrentProperty); }
            set { SetValue(IsCurrentProperty, value); }
        }

        /// <summary>
        /// The is dimmed property
        /// </summary>
        public static readonly DependencyProperty IsDimmedProperty =
            DependencyProperty.Register("IsDimmed", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether the slot is shown dimmed.
        /// </summary>
        /// <value>
        /// <c>true</c> if this slot is dimmed; otherwise, <c>false</c>.
        /// </value>
        public bool IsDimmed
        {
            get { return (bool)GetValue(IsDimmedProperty); }
            set { SetValue(IsDimmedProperty, value); }
        }

        /// <summary>
        /// The is empty property
        /// </summary>
        public static readonly DependencyProperty IsEmptyProperty =
            DependencyProperty.Register("IsEmpty", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether the slot has no item.
        /// </summary>
        /// <value>
        /// <c>true</c> if this slot is empty; otherwise, <c>false</c>.
        /// </value>
        public bool IsEmpty
        {
            get { return (bool)GetValue(IsEmptyProperty); }
            set { SetValue(IsEmptyProperty, value); }
        }

        /// <summary>
        /// The activation count property
        /// </summary>
        public static readonly DependencyProperty ActivationCountProperty =
            DependencyProperty.Register("ActivationCount", typeof(int), typeOfThis,
            new FrameworkPropertyMetadata(0));

        /// <summary>
        /// Gets or sets a counter of the uses of the slot's item; every change starts a blink.
        /// </summary>
        /// <value>
        /// The activation count.
        /// </value>
        public int ActivationCount
        {
            get { return (int)GetValue(ActivationCountProperty); }
            set { SetValue(ActivationCountProperty, value); }
        }

        /// <summary>
        /// The is blinking property
        /// </summary>
        public static readonly DependencyProperty IsBlinkingProperty =
            DependencyProperty.Register("IsBlinking", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether the slot blinks.
        /// </summary>
        /// <value>
        /// <c>true</c> if this slot is blinking; otherwise, <c>false</c>.
        /// </value>
        public bool IsBlinking
        {
            get { return (bool)GetValue(IsBlinkingProperty); }
            set { SetValue(IsBlinkingProperty, value); }
        }

        /// <summary>
        /// The is drag over property
        /// </summary>
        public static readonly DependencyProperty IsDragOverProperty =
            DependencyProperty.Register("IsDragOver", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether a drag is over this slot.
        /// </summary>
        /// <value>
        /// <c>true</c> if a drag is over this slot; otherwise, <c>false</c>.
        /// </value>
        public bool IsDragOver
        {
            get { return (bool)GetValue(IsDragOverProperty); }
            set { SetValue(IsDragOverProperty, value); }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SlotBarItem"/> class.
        /// </summary>
        public SlotBarItem()
            : base()
        {
        }
    }
}
