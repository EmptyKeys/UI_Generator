using System.Windows;
using System.Windows.Input;

namespace EmptyKeys.UserInterface.Designer
{
    /// <summary>
    /// Markup tags in TextBlock text for the designer. WPF does not read the tags (the designer shows them as text),
    /// the generator emits <see cref="LinkCommandProperty"/> for the library.
    /// </summary>
    public static class TextMarkup
    {
        /// <summary>
        /// The link command attached property: the command of the links created from markup, run with the URI of the
        /// link as the parameter. It is inherited, a command set on the root serves every text block.
        /// </summary>
        public static readonly DependencyProperty LinkCommandProperty =
            DependencyProperty.RegisterAttached("LinkCommand", typeof(ICommand), typeof(TextMarkup),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets the link command.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <returns></returns>
        public static ICommand GetLinkCommand(DependencyObject target)
        {
            return (ICommand)target.GetValue(LinkCommandProperty);
        }

        /// <summary>
        /// Sets the link command.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="value">The value.</param>
        public static void SetLinkCommand(DependencyObject target, ICommand value)
        {
            target.SetValue(LinkCommandProperty, value);
        }
    }
}
