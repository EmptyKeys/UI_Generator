using System.Windows;
using System.Windows.Input;

namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements one gesture of one action of an input map for the XAML designer: a key (Key, Modifiers,
    /// AnyModifiers), a gamepad button, a direction of the D-pad or a thumb stick (GamepadInput, Direction) or a
    /// trigger (GamepadInput). A mapping with only Action leaves the action without input.
    /// </summary>
    public class InputMapping : DependencyObject
    {
        /// <summary>
        /// The action property
        /// </summary>
        public static readonly DependencyProperty ActionProperty =
            DependencyProperty.Register("Action", typeof(InputAction), typeof(InputMapping), new PropertyMetadata(InputAction.Press));

        /// <summary>
        /// The key property
        /// </summary>
        public static readonly DependencyProperty KeyProperty =
            DependencyProperty.Register("Key", typeof(Key), typeof(InputMapping), new PropertyMetadata(Key.None));

        /// <summary>
        /// The modifiers property
        /// </summary>
        public static readonly DependencyProperty ModifiersProperty =
            DependencyProperty.Register("Modifiers", typeof(ModifierKeys), typeof(InputMapping), new PropertyMetadata(ModifierKeys.None));

        /// <summary>
        /// The any modifiers property
        /// </summary>
        public static readonly DependencyProperty AnyModifiersProperty =
            DependencyProperty.Register("AnyModifiers", typeof(bool), typeof(InputMapping), new PropertyMetadata(false));

        /// <summary>
        /// The gamepad input property
        /// </summary>
        public static readonly DependencyProperty GamepadInputProperty =
            DependencyProperty.Register("GamepadInput", typeof(GamepadInput), typeof(InputMapping), new PropertyMetadata(GamepadInput.None));

        /// <summary>
        /// The direction property
        /// </summary>
        public static readonly DependencyProperty DirectionProperty =
            DependencyProperty.Register("Direction", typeof(FocusNavigationDirection), typeof(InputMapping), new PropertyMetadata(FocusNavigationDirection.Up));

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        public InputAction Action
        {
            get { return (InputAction)GetValue(ActionProperty); }
            set { SetValue(ActionProperty, value); }
        }

        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        public Key Key
        {
            get { return (Key)GetValue(KeyProperty); }
            set { SetValue(KeyProperty, value); }
        }

        /// <summary>
        /// Gets or sets the modifiers of the key.
        /// </summary>
        public ModifierKeys Modifiers
        {
            get { return (ModifierKeys)GetValue(ModifiersProperty); }
            set { SetValue(ModifiersProperty, value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the key matches whatever modifiers are held.
        /// </summary>
        public bool AnyModifiers
        {
            get { return (bool)GetValue(AnyModifiersProperty); }
            set { SetValue(AnyModifiersProperty, value); }
        }

        /// <summary>
        /// Gets or sets the gamepad input: a button, the D-pad, a thumb stick or a trigger.
        /// </summary>
        public GamepadInput GamepadInput
        {
            get { return (GamepadInput)GetValue(GamepadInputProperty); }
            set { SetValue(GamepadInputProperty, value); }
        }

        /// <summary>
        /// Gets or sets the direction of the D-pad or the thumb stick: Left, Right, Up or Down.
        /// </summary>
        public FocusNavigationDirection Direction
        {
            get { return (FocusNavigationDirection)GetValue(DirectionProperty); }
            set { SetValue(DirectionProperty, value); }
        }

        /// <summary>
        /// The hint text property: the label of the action in a hint bar (InputMap.SetHint). A mapping with only a
        /// label and no gesture labels the action and leaves its gestures as they are.
        /// </summary>
        public static readonly DependencyProperty HintTextProperty =
            DependencyProperty.Register("HintText", typeof(string), typeof(InputMapping), new PropertyMetadata(null));

        /// <summary>
        /// The hint order property: the place of the action in a hint bar.
        /// </summary>
        public static readonly DependencyProperty HintOrderProperty =
            DependencyProperty.Register("HintOrder", typeof(int), typeof(InputMapping), new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the label of the action in a hint bar.
        /// </summary>
        public string HintText
        {
            get { return (string)GetValue(HintTextProperty); }
            set { SetValue(HintTextProperty, value); }
        }

        /// <summary>
        /// Gets or sets the place of the action in a hint bar.
        /// </summary>
        public int HintOrder
        {
            get { return (int)GetValue(HintOrderProperty); }
            set { SetValue(HintOrderProperty, value); }
        }
    }
}
