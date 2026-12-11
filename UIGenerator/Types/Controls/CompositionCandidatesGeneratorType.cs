using System;
using EmptyKeys.UserInterface.Designer;

namespace EmptyKeys.UserInterface.Generator.Types.Controls
{
    /// <summary>
    /// Implements generator of the list of candidates of an input method composition
    /// </summary>
    /// <seealso cref="EmptyKeys.UserInterface.Generator.Types.ItemsControlGeneratorType" />
    public class CompositionCandidatesGeneratorType : ItemsControlGeneratorType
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
                return typeof(CompositionCandidates);
            }
        }
    }
}
