using System;
using EmptyKeys.UserInterface.Designer;

namespace EmptyKeys.UserInterface.Generator.Types.Controls
{
    /// <summary>
    /// Implements the generator of the input gesture glyph (its gesture comes from a binding)
    /// </summary>
    /// <seealso cref="EmptyKeys.UserInterface.Generator.Types.ControlGeneratorType" />
    public class InputGestureGlyphGeneratorType : ControlGeneratorType
    {
        /// <summary>
        /// Gets the type of the xaml.
        /// </summary>
        /// <value>
        /// The type of the xaml.
        /// </value>
        public override Type XamlType
        {
            get
            {
                return typeof(InputGestureGlyph);
            }
        }
    }
}
