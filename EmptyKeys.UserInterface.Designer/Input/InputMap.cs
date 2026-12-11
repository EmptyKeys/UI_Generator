using System.Collections.Generic;
using System.Windows;

namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// Implements the input map for the XAML designer: the mappings of the map, the map it is based on, and the
    /// inherited attached property Map.
    /// </summary>
    public class InputMap : List<InputMapping>
    {
        /// <summary>
        /// The map property
        /// </summary>
        public static readonly DependencyProperty MapProperty =
            DependencyProperty.RegisterAttached("Map", typeof(InputMap), typeof(InputMap),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

        /// <summary>
        /// Gets or sets the map that gives the gestures of the actions this map does not map.
        /// </summary>
        /// <value>
        /// The map it is based on; null for the default map.
        /// </value>
        public InputMap BasedOn { get; set; }

        /// <summary>
        /// Gets the map.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public static InputMap GetMap(DependencyObject obj)
        {
            return (InputMap)obj.GetValue(MapProperty);
        }

        /// <summary>
        /// Sets the map.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <param name="value">The value.</param>
        public static void SetMap(DependencyObject obj, InputMap value)
        {
            obj.SetValue(MapProperty, value);
        }
    }
}
