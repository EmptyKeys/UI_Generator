using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Implements a row of item slots (a game toolbar) for the designer and the generator
    /// </summary>
    public class SlotBar : ItemsControl
    {
        private static readonly Type typeOfThis = typeof(SlotBar);

        /// <summary>
        /// The selected index property
        /// </summary>
        public static readonly DependencyProperty SelectedIndexProperty =
            DependencyProperty.Register("SelectedIndex", typeof(int), typeOfThis,
            new FrameworkPropertyMetadata(-1));

        /// <summary>
        /// Gets or sets the index of the slot shown as selected.
        /// </summary>
        /// <value>
        /// The index of the selected slot.
        /// </value>
        public int SelectedIndex
        {
            get { return (int)GetValue(SelectedIndexProperty); }
            set { SetValue(SelectedIndexProperty, value); }
        }

        /// <summary>
        /// The slot command property
        /// </summary>
        public static readonly DependencyProperty SlotCommandProperty =
            DependencyProperty.Register("SlotCommand", typeof(ICommand), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the command of a left click on a slot.
        /// </summary>
        /// <value>
        /// The slot command.
        /// </value>
        public ICommand SlotCommand
        {
            get { return (ICommand)GetValue(SlotCommandProperty); }
            set { SetValue(SlotCommandProperty, value); }
        }

        /// <summary>
        /// The delay slot command property
        /// </summary>
        public static readonly DependencyProperty DelaySlotCommandProperty =
            DependencyProperty.Register("DelaySlotCommand", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets a value indicating whether a left click waits for the double click time before it executes
        /// the slot command.
        /// </summary>
        /// <value>
        /// <c>true</c> if the slot command waits for the double click time; otherwise, <c>false</c>.
        /// </value>
        public bool DelaySlotCommand
        {
            get { return (bool)GetValue(DelaySlotCommandProperty); }
            set { SetValue(DelaySlotCommandProperty, value); }
        }

        /// <summary>
        /// The clear slot command property
        /// </summary>
        public static readonly DependencyProperty ClearSlotCommandProperty =
            DependencyProperty.Register("ClearSlotCommand", typeof(ICommand), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the command of a right click, a double click and Enter.
        /// </summary>
        /// <value>
        /// The clear slot command.
        /// </value>
        public ICommand ClearSlotCommand
        {
            get { return (ICommand)GetValue(ClearSlotCommandProperty); }
            set { SetValue(ClearSlotCommandProperty, value); }
        }

        /// <summary>
        /// The drop command property
        /// </summary>
        public static readonly DependencyProperty DropCommandProperty =
            DependencyProperty.Register("DropCommand", typeof(ICommand), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the command of data of another list dropped on a slot.
        /// </summary>
        /// <value>
        /// The drop command.
        /// </value>
        public ICommand DropCommand
        {
            get { return (ICommand)GetValue(DropCommandProperty); }
            set { SetValue(DropCommandProperty, value); }
        }

        /// <summary>
        /// The swap command property
        /// </summary>
        public static readonly DependencyProperty SwapCommandProperty =
            DependencyProperty.Register("SwapCommand", typeof(ICommand), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the command of a slot dropped on another slot.
        /// </summary>
        /// <value>
        /// The swap command.
        /// </value>
        public ICommand SwapCommand
        {
            get { return (ICommand)GetValue(SwapCommandProperty); }
            set { SetValue(SwapCommandProperty, value); }
        }

        /// <summary>
        /// The remove command property
        /// </summary>
        public static readonly DependencyProperty RemoveCommandProperty =
            DependencyProperty.Register("RemoveCommand", typeof(ICommand), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the command of a slot dropped outside the bar.
        /// </summary>
        /// <value>
        /// The remove command.
        /// </value>
        public ICommand RemoveCommand
        {
            get { return (ICommand)GetValue(RemoveCommandProperty); }
            set { SetValue(RemoveCommandProperty, value); }
        }

        /// <summary>
        /// The slot key texts property
        /// </summary>
        public static readonly DependencyProperty SlotKeyTextsProperty =
            DependencyProperty.Register("SlotKeyTexts", typeof(IList), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the key text of each slot by slot index.
        /// </summary>
        /// <value>
        /// The slot key texts.
        /// </value>
        public IList SlotKeyTexts
        {
            get { return (IList)GetValue(SlotKeyTextsProperty); }
            set { SetValue(SlotKeyTextsProperty, value); }
        }

        /// <summary>
        /// The show slot keys property
        /// </summary>
        public static readonly DependencyProperty ShowSlotKeysProperty =
            DependencyProperty.Register("ShowSlotKeys", typeof(bool), typeOfThis,
            new FrameworkPropertyMetadata(true));

        /// <summary>
        /// Gets or sets a value indicating whether the slots show their key texts.
        /// </summary>
        /// <value>
        /// <c>true</c> if the key texts are shown; otherwise, <c>false</c>.
        /// </value>
        public bool ShowSlotKeys
        {
            get { return (bool)GetValue(ShowSlotKeysProperty); }
            set { SetValue(ShowSlotKeysProperty, value); }
        }

        /// <summary>
        /// The title property
        /// </summary>
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the text shown above the slots.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        /// <summary>
        /// The page labels property
        /// </summary>
        public static readonly DependencyProperty PageLabelsProperty =
            DependencyProperty.Register("PageLabels", typeof(IEnumerable), typeOfThis,
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the labels of the pages.
        /// </summary>
        /// <value>
        /// The page labels.
        /// </value>
        public IEnumerable PageLabels
        {
            get { return (IEnumerable)GetValue(PageLabelsProperty); }
            set { SetValue(PageLabelsProperty, value); }
        }

        /// <summary>
        /// The current page property
        /// </summary>
        public static readonly DependencyProperty CurrentPageProperty =
            DependencyProperty.Register("CurrentPage", typeof(int), typeOfThis,
            new FrameworkPropertyMetadata(0));

        /// <summary>
        /// Gets or sets the index of the page whose marker is shown as the current one.
        /// </summary>
        /// <value>
        /// The index of the current page.
        /// </value>
        public int CurrentPage
        {
            get { return (int)GetValue(CurrentPageProperty); }
            set { SetValue(CurrentPageProperty, value); }
        }

        /// <summary>
        /// The blink duration property
        /// </summary>
        public static readonly DependencyProperty BlinkDurationProperty =
            DependencyProperty.Register("BlinkDuration", typeof(float), typeOfThis,
            new FrameworkPropertyMetadata(400f));

        /// <summary>
        /// Gets or sets how long a slot blinks, in milliseconds.
        /// </summary>
        /// <value>
        /// The blink duration in milliseconds.
        /// </value>
        public float BlinkDuration
        {
            get { return (float)GetValue(BlinkDurationProperty); }
            set { SetValue(BlinkDurationProperty, value); }
        }

        /// <summary>
        /// Initializes the <see cref="SlotBar"/> class.
        /// </summary>
        static SlotBar()
        {
            // one horizontal row, like the control of the library
            FrameworkElementFactory panel = new FrameworkElementFactory(typeof(StackPanel));
            panel.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
            ItemsPanelTemplate template = new ItemsPanelTemplate(panel);
            template.Seal();
            ItemsPanelProperty.OverrideMetadata(typeOfThis, new FrameworkPropertyMetadata(template));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SlotBar"/> class.
        /// </summary>
        public SlotBar()
            : base()
        {
        }

        /// <summary>
        /// Determines whether the item is a slot itself.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns></returns>
        protected override bool IsItemItsOwnContainerOverride(object item)
        {
            return item is SlotBarItem;
        }

        /// <summary>
        /// Creates the slot of an item.
        /// </summary>
        /// <returns></returns>
        protected override DependencyObject GetContainerForItemOverride()
        {
            return new SlotBarItem();
        }
    }
}
