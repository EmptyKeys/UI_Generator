using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Windows;
using EmptyKeys.UserInterface.Designer.Input;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements generator for the input map value: a new map with one SetGestures call per mapped action. A map is
    /// changed in place and other maps are based on it, so a map that is a resource of the file is never copied: a
    /// setter value, an attached property value and the map a map is based on refer to the resource.
    /// </summary>
    public class InputMapGeneratorValue : IGeneratorValue
    {
        /// <summary>
        /// Gets the type of the value.
        /// </summary>
        /// <value>
        /// The type of the value.
        /// </value>
        public Type ValueType
        {
            get
            {
                return typeof(InputMap);
            }
        }

        /// <summary>
        /// Generates code for value
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="value">The value.</param>
        /// <param name="baseName">Name of the base.</param>
        /// <param name="dictionary">The dictionary.</param>
        /// <returns></returns>
        public CodeExpression Generate(CodeTypeDeclaration parentClass, CodeMemberMethod method, object value, string baseName, ResourceDictionary dictionary = null)
        {
            // a setter value: the resource of the file, looked up from the element the setter applies to
            object key = CodeComHelper.FindResourceKey(value);
            if (key != null)
            {
                return new CodeObjectCreateExpression("ResourceReferenceExpression", CodeComHelper.GetResourceKeyExpression(key));
            }

            return GenerateMap(method, (InputMap)value, baseName, null);
        }

        /// <summary>
        /// Generates a new map: the map it is based on, then the gestures of each mapped action.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="map">The map.</param>
        /// <param name="baseName">Name of the base.</param>
        /// <param name="element">The element the map is set on, which finds the resource the map is based on; null in a
        /// resource or a setter.</param>
        /// <returns>The variable of the map.</returns>
        public static CodeExpression GenerateMap(CodeMemberMethod method, InputMap map, string baseName, CodeExpression element)
        {
            CodeExpression basedOn = null;
            if (map.BasedOn != null)
            {
                basedOn = GenerateBasedOn(method, map.BasedOn, baseName, element);
            }

            string mapVar = baseName + "_map";
            CodeObjectCreateExpression create = basedOn == null
                ? new CodeObjectCreateExpression("InputMap")
                : new CodeObjectCreateExpression("InputMap", basedOn);
            method.Statements.Add(new CodeVariableDeclarationStatement("InputMap", mapVar, create));
            CodeVariableReferenceExpression mapRef = new CodeVariableReferenceExpression(mapVar);

            // the mappings of an action replace the gestures it has in the base map
            List<InputAction> actions = new List<InputAction>();
            Dictionary<InputAction, List<CodeExpression>> gestures = new Dictionary<InputAction, List<CodeExpression>>();
            List<InputMapping> labels = new List<InputMapping>();
            foreach (InputMapping mapping in map)
            {
                if (mapping.ReadLocalValue(InputMapping.ActionProperty) == DependencyProperty.UnsetValue)
                {
                    CodeComHelper.GenerateError(method, "InputMapping needs an Action.");
                    continue;
                }

                // the label of the action in a hint bar; a mapping with only a label leaves the gestures as they are
                bool hasHint = mapping.ReadLocalValue(InputMapping.HintTextProperty) != DependencyProperty.UnsetValue
                    || mapping.ReadLocalValue(InputMapping.HintOrderProperty) != DependencyProperty.UnsetValue;
                if (hasHint)
                {
                    labels.Add(mapping);
                    if (mapping.ReadLocalValue(InputMapping.KeyProperty) == DependencyProperty.UnsetValue
                        && mapping.ReadLocalValue(InputMapping.GamepadInputProperty) == DependencyProperty.UnsetValue)
                    {
                        continue;
                    }
                }

                CodeExpression gesture;
                if (!TryGenerateGesture(method, mapping, out gesture))
                {
                    continue;
                }

                List<CodeExpression> list;
                if (!gestures.TryGetValue(mapping.Action, out list))
                {
                    list = new List<CodeExpression>();
                    gestures.Add(mapping.Action, list);
                    actions.Add(mapping.Action);
                }

                if (gesture != null)
                {
                    list.Add(gesture);
                }
            }

            foreach (InputAction action in actions)
            {
                List<CodeExpression> parameters = new List<CodeExpression>();
                parameters.Add(new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("InputAction"), action.ToString()));
                parameters.AddRange(gestures[action]);
                method.Statements.Add(new CodeMethodInvokeExpression(mapRef, "SetGestures", parameters.ToArray()));
            }

            // a DynamicResource label is no value here (the mapping is in no tree): the map gets its key and looks it up
            // from the element that takes the action
            foreach (InputMapping label in labels)
            {
                if (CodeComHelper.GetResourceReferenceKey(label.ReadLocalValue(InputMapping.HintOrderProperty)) != null)
                {
                    CodeComHelper.GenerateError(method, "HintOrder of an InputMapping takes a value, not a DynamicResource.");
                    continue;
                }

                CodeExpression action = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("InputAction"), label.Action.ToString());
                object resourceKey = CodeComHelper.GetResourceReferenceKey(label.ReadLocalValue(InputMapping.HintTextProperty));
                method.Statements.Add(resourceKey != null
                    ? new CodeMethodInvokeExpression(mapRef, "SetHintResource", action, CodeComHelper.GetResourceKeyExpression(resourceKey),
                        new CodePrimitiveExpression(label.HintOrder))
                    : new CodeMethodInvokeExpression(mapRef, "SetHint", action, new CodePrimitiveExpression(label.HintText),
                        new CodePrimitiveExpression(label.HintOrder)));
            }

            return mapRef;
        }

        // the resource itself: from the dictionary being generated, or found from the element; a map that is no
        // resource is created here
        private static CodeExpression GenerateBasedOn(CodeMemberMethod method, InputMap basedOn, string baseName, CodeExpression element)
        {
            object key = CodeComHelper.FindResourceKey(basedOn);
            if (key == null)
            {
                return GenerateMap(method, basedOn, baseName + "_b", element);
            }

            CodeExpression keyExpression = CodeComHelper.GetResourceKeyExpression(key);
            CodeExpression resource;
            ResourceDictionary scope = CodeComHelper.ResourceScope;
            if (scope != null && scope.Contains(key) && ReferenceEquals(scope[key], basedOn))
            {
                resource = new CodeIndexerExpression(CodeComHelper.ResourceScopeExpression, keyExpression);
            }
            else if (element != null)
            {
                resource = new CodeMethodInvokeExpression(element, "FindResource", keyExpression);
            }
            else
            {
                CodeComHelper.GenerateError(method, "The InputMap resource '" + key + "' of BasedOn is not in this resource dictionary.");
                return null;
            }

            return new CodeCastExpression("InputMap", resource);
        }

        private static bool TryGenerateGesture(CodeMemberMethod method, InputMapping mapping, out CodeExpression gesture)
        {
            gesture = null;
            bool hasKey = mapping.ReadLocalValue(InputMapping.KeyProperty) != DependencyProperty.UnsetValue;
            bool hasInput = mapping.ReadLocalValue(InputMapping.GamepadInputProperty) != DependencyProperty.UnsetValue;
            bool hasDirection = mapping.ReadLocalValue(InputMapping.DirectionProperty) != DependencyProperty.UnsetValue;
            bool hasModifiers = mapping.ReadLocalValue(InputMapping.ModifiersProperty) != DependencyProperty.UnsetValue
                || mapping.ReadLocalValue(InputMapping.AnyModifiersProperty) != DependencyProperty.UnsetValue;
            string error = null;
            bool isMove = mapping.GamepadInput == GamepadInput.DPad || mapping.GamepadInput == GamepadInput.LeftThumbStick
                || mapping.GamepadInput == GamepadInput.RightThumbStick;
            if (hasKey && hasInput)
            {
                error = "InputMapping takes either Key or GamepadInput, not both.";
            }
            else if (hasModifiers && !hasKey)
            {
                error = "Modifiers and AnyModifiers of an InputMapping need a Key.";
            }
            else if (hasDirection && !(hasInput && isMove))
            {
                error = "Direction needs the D-pad or a thumb stick as GamepadInput.";
            }
            else if (hasInput && isMove && !hasDirection)
            {
                error = "GamepadInput " + mapping.GamepadInput + " needs a Direction.";
            }
            else if (hasInput && mapping.GamepadInput == GamepadInput.None)
            {
                error = "GamepadInput None is no input: leave out the gesture to map the action to no input.";
            }
            else if (hasDirection && mapping.Direction != System.Windows.Input.FocusNavigationDirection.Left
                && mapping.Direction != System.Windows.Input.FocusNavigationDirection.Right
                && mapping.Direction != System.Windows.Input.FocusNavigationDirection.Up
                && mapping.Direction != System.Windows.Input.FocusNavigationDirection.Down)
            {
                error = "Direction " + mapping.Direction + " is not Left, Right, Up or Down.";
            }

            if (error != null)
            {
                CodeComHelper.GenerateError(method, error);
                return false;
            }

            if (hasKey)
            {
                CodeExpression key = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("KeyCode"), mapping.Key.ToString());
                gesture = mapping.AnyModifiers
                    ? new CodeObjectCreateExpression("KeyGesture", key, new CodePrimitiveExpression(true))
                    : new CodeObjectCreateExpression("KeyGesture", key, GenerateModifiers(mapping.Modifiers));
            }
            else if (hasInput)
            {
                CodeExpression input = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("GamepadInput"), mapping.GamepadInput.ToString());
                if (isMove)
                {
                    gesture = new CodeObjectCreateExpression("GamepadMoveGesture", input,
                        new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("FocusNavigationDirection"), mapping.Direction.ToString()));
                }
                else if (mapping.GamepadInput == GamepadInput.LeftTrigger || mapping.GamepadInput == GamepadInput.RightTrigger)
                {
                    gesture = new CodeObjectCreateExpression("GamepadTriggerGesture", input);
                }
                else
                {
                    gesture = new CodeObjectCreateExpression("GamepadGesture", input);
                }
            }

            return true;
        }

        // ModifierKeys.Control | ModifierKeys.Shift
        private static CodeExpression GenerateModifiers(System.Windows.Input.ModifierKeys modifiers)
        {
            CodeTypeReferenceExpression type = new CodeTypeReferenceExpression("ModifierKeys");
            CodeExpression result = null;
            foreach (System.Windows.Input.ModifierKeys flag in new[] { System.Windows.Input.ModifierKeys.Alt, System.Windows.Input.ModifierKeys.Control,
                System.Windows.Input.ModifierKeys.Shift, System.Windows.Input.ModifierKeys.Windows })
            {
                if ((modifiers & flag) == 0)
                {
                    continue;
                }

                CodeExpression field = new CodeFieldReferenceExpression(type, flag.ToString());
                result = result == null ? field : new CodeBinaryOperatorExpression(result, CodeBinaryOperatorType.BitwiseOr, field);
            }

            return result ?? new CodeFieldReferenceExpression(type, "None");
        }
    }
}
