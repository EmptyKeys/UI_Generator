namespace EmptyKeys.UserInterface.Designer.Input
{
    /// <summary>
    /// An action of a control that an InputMap maps to the input gestures that trigger it.
    /// </summary>
    public enum InputAction
    {
        /// <summary>
        /// Presses a button: the button is pressed while the input is down. Default: Enter, Space, the A button.
        /// </summary>
        Press,

        /// <summary>
        /// Activates the focused item: a menu item, a slot of a slot bar, the item of an open combo box. Default:
        /// Enter, the A button.
        /// </summary>
        Accept,

        /// <summary>
        /// Closes a menu or an open combo box. Default: Escape, the B button.
        /// </summary>
        Cancel,

        /// <summary>
        /// Opens and closes the drop-down of a combo box. Default: Alt+Down, the A button.
        /// </summary>
        ToggleDropDown,

        /// <summary>
        /// Moves up in a list, combo box, data grid or menu. Default: Up with any modifiers, the D-pad up.
        /// </summary>
        MoveUp,

        /// <summary>
        /// Moves down in a list, combo box, data grid or menu. Default: Down with any modifiers, the D-pad down.
        /// </summary>
        MoveDown,

        /// <summary>
        /// Moves left in a list, combo box, tab control, menu, slot bar, slider or numeric text box. Default: Left with
        /// any modifiers, the D-pad left.
        /// </summary>
        MoveLeft,

        /// <summary>
        /// Moves right in a list, combo box, tab control, menu, slot bar, slider or numeric text box. Default: Right
        /// with any modifiers, the D-pad right.
        /// </summary>
        MoveRight,

        /// <summary>
        /// Moves to the first item of a list, combo box or tab control. Default: Home with any modifiers.
        /// </summary>
        MoveToHome,

        /// <summary>
        /// Moves to the last item of a list, combo box or tab control. Default: End with any modifiers.
        /// </summary>
        MoveToEnd,

        /// <summary>
        /// Moves a page up in a list. Default: Page Up with any modifiers.
        /// </summary>
        MovePageUp,

        /// <summary>
        /// Moves a page down in a list. Default: Page Down with any modifiers.
        /// </summary>
        MovePageDown,

        /// <summary>
        /// Selects all items of a list or data grid. Default: Ctrl+A and Ctrl+/ (the / key of the main keyboard and of
        /// the numeric keypad).
        /// </summary>
        SelectAll,

        /// <summary>
        /// Opens the context menu of the focused element. Default: the Apps key with any modifiers, Shift+F10.
        /// </summary>
        ContextMenu,

        /// <summary>
        /// Moves the focus to the control above. Default: Up, the D-pad up, the left thumb stick up.
        /// </summary>
        MoveFocusUp,

        /// <summary>
        /// Moves the focus to the control below. Default: Down, the D-pad down, the left thumb stick down.
        /// </summary>
        MoveFocusDown,

        /// <summary>
        /// Moves the focus to the control on the left. Default: Left, the D-pad left, the left thumb stick left.
        /// </summary>
        MoveFocusLeft,

        /// <summary>
        /// Moves the focus to the control on the right. Default: Right, the D-pad right, the left thumb stick right.
        /// </summary>
        MoveFocusRight,

        /// <summary>
        /// Moves the focus to the next control in tab order, or to the next item of a menu. Default: Tab.
        /// </summary>
        MoveFocusNext,

        /// <summary>
        /// Moves the focus to the previous control in tab order, or to the previous item of a menu. Default: Shift+Tab.
        /// </summary>
        MoveFocusPrevious,

        /// <summary>
        /// Selects the next tab of a tab control, also from its content. Default: E, the right trigger.
        /// </summary>
        NextTabItem,

        /// <summary>
        /// Selects the previous tab of a tab control, also from its content. Default: Q, the left trigger.
        /// </summary>
        PreviousTabItem,

        /// <summary>
        /// Shows the on-screen keyboard for a text box. Default: the A button.
        /// </summary>
        ShowVirtualKeyboard,

        /// <summary>
        /// Presses the selected key of the on-screen keyboard. Default: the A button.
        /// </summary>
        KeyboardPress,

        /// <summary>
        /// Hides the on-screen keyboard. Default: the B button.
        /// </summary>
        KeyboardClose,

        /// <summary>
        /// Backspace on the on-screen keyboard. Default: the C button.
        /// </summary>
        KeyboardBackspace,

        /// <summary>
        /// Space on the on-screen keyboard. Default: the D button.
        /// </summary>
        KeyboardSpace,

        /// <summary>
        /// Moves the caret left from the on-screen keyboard. Default: the left shoulder button.
        /// </summary>
        KeyboardCaretLeft,

        /// <summary>
        /// Moves the caret right from the on-screen keyboard. Default: the right shoulder button.
        /// </summary>
        KeyboardCaretRight,

        /// <summary>
        /// Moves the selected key of the on-screen keyboard up. Default: the D-pad up, the left thumb stick up.
        /// </summary>
        KeyboardMoveUp,

        /// <summary>
        /// Moves the selected key of the on-screen keyboard down. Default: the D-pad down, the left thumb stick down.
        /// </summary>
        KeyboardMoveDown,

        /// <summary>
        /// Moves the selected key of the on-screen keyboard left. Default: the D-pad left, the left thumb stick left.
        /// </summary>
        KeyboardMoveLeft,

        /// <summary>
        /// Moves the selected key of the on-screen keyboard right. Default: the D-pad right, the left thumb stick
        /// right.
        /// </summary>
        KeyboardMoveRight,

        /// <summary>
        /// Selects the focused item of a list box (Multiple and Extended mode) or the focused row of a data grid
        /// (Extended mode); in these lists the gamepad moves only the focus. Alone it selects only the focused item;
        /// with SelectToggleModifier held it toggles the item; with SelectRangeModifier held it selects from where the
        /// range starts to the focused item; with both it selects all items that are not hidden or collapsed. Default:
        /// the A button.
        /// </summary>
        SelectItem,

        /// <summary>
        /// Held while SelectItem is pressed, the item is toggled and the rest of the selection stays; held with
        /// SelectItem while the focus moves, the items are selected as they are passed. Default: the right shoulder
        /// button.
        /// </summary>
        SelectToggleModifier,

        /// <summary>
        /// Held while SelectItem is pressed, the items from where the range starts to the focused item become the
        /// selection; held while the focus moves, the range keeps its start. Default: the left shoulder button.
        /// </summary>
        SelectRangeModifier,

        /// <summary>
        /// Clears the text of the focused text box that has text and is not read only. Default: the C button.
        /// </summary>
        ClearText
    }
}
