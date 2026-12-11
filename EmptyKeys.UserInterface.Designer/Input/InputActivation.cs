namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements fake InputActivation enum to support XAML designer: when an input binding runs its command.
    /// </summary>
    public enum InputActivation
    {
        /// <summary>
        /// When the gesture is pressed.
        /// </summary>
        Press,

        /// <summary>
        /// When the key or button of the gesture is released.
        /// </summary>
        Release,

        /// <summary>
        /// Once the key or button of the gesture has been held for the hold time.
        /// </summary>
        Hold
    }
}
