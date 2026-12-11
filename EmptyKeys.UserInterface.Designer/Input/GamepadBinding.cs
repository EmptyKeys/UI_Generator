using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements binding for Game Pad input and Input Gesture
    /// </summary>
    public class GamepadBinding : InputBinding
    {
        /// <summary>
        /// The input property
        /// </summary>
        public static readonly DependencyProperty GamepadInputProperty =
            DependencyProperty.Register("GamepadInput", typeof(GamepadInput), typeof(GamepadBinding),
            new FrameworkPropertyMetadata(GamepadInput.None, FrameworkPropertyMetadataOptions.None, new PropertyChangedCallback(OnInputChanged)));

        /// <summary>
        /// Gets or sets the input.
        /// </summary>
        /// <value>
        /// The input.
        /// </value>
        public GamepadInput GamepadInput
        {
            get { return (GamepadInput)GetValue(GamepadInputProperty); }
            set { SetValue(GamepadInputProperty, value); }
        }

        private static void OnInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GamepadBinding binding = d as GamepadBinding;
            binding.Gesture = new GamepadGesture((GamepadInput) e.NewValue);
        }

        /// <summary>
        /// Gets or sets the gesture.
        /// </summary>
        /// <value>
        /// The gesture.
        /// </value>
        /// <exception cref="System.ArgumentException">Wrong Input Gesture type. Expected GamepadGesture.</exception>
        public override InputGesture Gesture
        {
            get
            {
                return base.Gesture as GamepadGesture;
            }
            set
            {
                GamepadGesture gpGesture = value as GamepadGesture;
                if (gpGesture != null)
                {
                    base.Gesture = value;                    
                }
                else
                {
                    throw new ArgumentException("Wrong Input Gesture type. Expected GamepadGesture.");
                }
            }
        }

        /// <summary>
        /// The hint text property: the label of the binding in a hint bar
        /// </summary>
        public static readonly DependencyProperty HintTextProperty =
            DependencyProperty.Register("HintText", typeof(string), typeof(GamepadBinding), new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the label of the binding in a hint bar.
        /// </summary>
        public string HintText
        {
            get { return (string)GetValue(HintTextProperty); }
            set { SetValue(HintTextProperty, value); }
        }

        /// <summary>
        /// The hint order property: the place of the binding in a hint bar
        /// </summary>
        public static readonly DependencyProperty HintOrderProperty =
            DependencyProperty.Register("HintOrder", typeof(int), typeof(GamepadBinding), new FrameworkPropertyMetadata(0));

        /// <summary>
        /// Gets or sets the place of the binding in a hint bar.
        /// </summary>
        public int HintOrder
        {
            get { return (int)GetValue(HintOrderProperty); }
            set { SetValue(HintOrderProperty, value); }
        }

        /// <summary>
        /// The activate on property: when the command runs
        /// </summary>
        public static readonly DependencyProperty ActivateOnProperty =
            DependencyProperty.Register("ActivateOn", typeof(InputActivation), typeof(GamepadBinding), new FrameworkPropertyMetadata(InputActivation.Press));

        /// <summary>
        /// Gets or sets when the command runs: on the press, on the release, or after the button is held.
        /// </summary>
        public InputActivation ActivateOn
        {
            get { return (InputActivation)GetValue(ActivateOnProperty); }
            set { SetValue(ActivateOnProperty, value); }
        }

        /// <summary>
        /// The hold time property (milliseconds)
        /// </summary>
        public static readonly DependencyProperty HoldTimeProperty =
            DependencyProperty.Register("HoldTime", typeof(double), typeof(GamepadBinding), new FrameworkPropertyMetadata(500.0));

        /// <summary>
        /// Gets or sets how long, in milliseconds, the button is held to run a Hold binding.
        /// </summary>
        public double HoldTime
        {
            get { return (double)GetValue(HoldTimeProperty); }
            set { SetValue(HoldTimeProperty, value); }
        }

        /// <summary>
        /// The is repeat enabled property
        /// </summary>
        public static readonly DependencyProperty IsRepeatEnabledProperty =
            DependencyProperty.Register("IsRepeatEnabled", typeof(bool), typeof(GamepadBinding), new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets whether the command repeats while the button is held.
        /// </summary>
        public bool IsRepeatEnabled
        {
            get { return (bool)GetValue(IsRepeatEnabledProperty); }
            set { SetValue(IsRepeatEnabledProperty, value); }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GamepadBinding"/> class.
        /// </summary>
        public GamepadBinding()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GamepadBinding"/> class.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <param name="gesture">The gesture.</param>
        public GamepadBinding(ICommand command, GamepadGesture gesture)
            : base(command, gesture)
        {            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GamepadBinding"/> class.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <param name="input">The input.</param>
        public GamepadBinding(ICommand command, GamepadInput input)
            : this(command, new GamepadGesture(input))
        {
        }        
    }
}
