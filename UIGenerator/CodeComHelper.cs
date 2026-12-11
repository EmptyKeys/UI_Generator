using EmptyKeys.UserInterface.Designer;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using TextBlock = System.Windows.Controls.TextBlock;

namespace EmptyKeys.UserInterface.Generator
{
    /// <summary>
    /// Code Com helper methods
    /// </summary>
    public static class CodeComHelper
    {
        private static readonly string ResourceReferenceExpressionTypeName = "ResourceReferenceExpression";
        private static readonly string ResourceKeyPropertyName = "ResourceKey";
        private static List<string> supportedAttachedProperties = new List<string>();

        // the designer attached properties that are properties of the library control (set with SetValue, any value
        // the value generators know: brushes, thicknesses)
        private static readonly List<string> controlProperties = new List<string> { "FocusBorderBrush", "FocusBorderThickness" };
        private static List<string> ignoredProperties = new List<string>();

        private static object resourceScopeRoot;

        /// <summary>
        /// Gets or sets the resource dictionary being generated, null outside of one. A resource that uses another
        /// resource of the dictionary as itself (the map an input map is based on) reads it from
        /// <see cref="ResourceScopeExpression"/>.
        /// </summary>
        public static ResourceDictionary ResourceScope { get; set; }

        /// <summary>
        /// Gets or sets the expression of the dictionary being generated (elem.Resources).
        /// </summary>
        public static CodeExpression ResourceScopeExpression { get; set; }

        // the key of every resource value of the file (by identity), collected at the first binding that needs it
        private static Dictionary<object, object> fileResourceKeys;

        /// <summary>
        /// Gets or sets the root object of the XAML file being generated. Its resources are searched for the key of a
        /// resource a binding uses (StringFormat from a StaticResource). Null when no file is being generated.
        /// </summary>
        /// <value>
        /// The root object of the loaded XAML.
        /// </value>
        public static object ResourceScopeRoot
        {
            get
            {
                return resourceScopeRoot;
            }

            set
            {
                resourceScopeRoot = value;
                fileResourceKeys = null;
            }
        }

        /// <summary>
        /// Initializes the <see cref="CodeComHelper"/> class.
        /// </summary>
        static CodeComHelper()
        {
            supportedAttachedProperties.Add("IsSelected");
            supportedAttachedProperties.Add("ItemForItemContainer");
            supportedAttachedProperties.Add("Row");
            supportedAttachedProperties.Add("Column");
            supportedAttachedProperties.Add("RowSpan");
            supportedAttachedProperties.Add("ColumnSpan");
            supportedAttachedProperties.Add("TextEditor");
            supportedAttachedProperties.Add("CanContentScroll");
            supportedAttachedProperties.Add("HorizontalScrollBarVisibility");
            supportedAttachedProperties.Add("VerticalScrollBarVisibility");
            supportedAttachedProperties.Add("Sounds");
            supportedAttachedProperties.Add("Placement");
            supportedAttachedProperties.Add("ShowDuration");
            supportedAttachedProperties.Add("InitialShowDelay");
            supportedAttachedProperties.Add("Target");
            supportedAttachedProperties.Add("TargetName");
            supportedAttachedProperties.Add("TargetProperty");
            supportedAttachedProperties.Add("FrameWidth");
            supportedAttachedProperties.Add("FrameHeight");
            supportedAttachedProperties.Add("FramesPerSecond");
            supportedAttachedProperties.Add("Animate");
            supportedAttachedProperties.Add("Left");
            supportedAttachedProperties.Add("Right");
            supportedAttachedProperties.Add("Top");
            supportedAttachedProperties.Add("Bottom");
            supportedAttachedProperties.Add("Dock");
            supportedAttachedProperties.Add("Action");
            supportedAttachedProperties.Add("VerticalOffset");
            supportedAttachedProperties.Add("HorizontalOffset");
            supportedAttachedProperties.Add("IsDragSource");
            supportedAttachedProperties.Add("IsDropTarget");
            supportedAttachedProperties.Add("Command");
            supportedAttachedProperties.Add("CommandPath");
            supportedAttachedProperties.Add("CommandParameter");
            supportedAttachedProperties.Add("PanningMode");
            supportedAttachedProperties.Add("PanningRatio");
            supportedAttachedProperties.Add("PanningDeceleration");
            supportedAttachedProperties.Add("PanningDecelerationRate");
            supportedAttachedProperties.Add("PanningOverscroll");
            supportedAttachedProperties.Add("GamepadScrollSpeed");
            supportedAttachedProperties.Add("IsMouseWheelEnabled");
            supportedAttachedProperties.Add("SortingCommand");
            supportedAttachedProperties.Add("IsSoundEnabled");
            supportedAttachedProperties.Add("IsInputMethodEnabled");
            supportedAttachedProperties.Add("ShowOnDisabled");
            supportedAttachedProperties.Add("IsEnabled");
            supportedAttachedProperties.Add("IsSelectedDataEnabled");
            supportedAttachedProperties.Add("VirtualizedCacheMaxRows");
            supportedAttachedProperties.Add("VirtualizedCacheMaxItems");
            supportedAttachedProperties.Add("EnableVirtualization");
            supportedAttachedProperties.Add("FocusBorderBrush");
            supportedAttachedProperties.Add("FocusBorderThickness");
            supportedAttachedProperties.Add("ColorOverlay");
            supportedAttachedProperties.Add("TabIndexLeft");
            supportedAttachedProperties.Add("TabIndexRight");
            supportedAttachedProperties.Add("TabIndexUp");
            supportedAttachedProperties.Add("TabIndexDown");
            supportedAttachedProperties.Add("LinkCommand");
            supportedAttachedProperties.Add("DefaultValue");
            supportedAttachedProperties.Add("IsAutoScaleEnabled");
            supportedAttachedProperties.Add("AutoScaleMinimum");
            supportedAttachedProperties.Add("Map");
            supportedAttachedProperties.Add("ShowGlyphs");
            supportedAttachedProperties.Add("ShowKeyboardMouseGlyphs");

            ignoredProperties.Add("NameScope");
            ignoredProperties.Add("BaseUri");
            ignoredProperties.Add("XmlnsDictionary");
            ignoredProperties.Add("XmlNamespaceMaps");
            ignoredProperties.Add("IsSelectionActive");
            ignoredProperties.Add("XmlSpace");
            ignoredProperties.Add("DataType");
            ignoredProperties.Add("DataTypeString");
            ignoredProperties.Add("Mode");

            // a context menu of the library has no drop shadow
            ignoredProperties.Add("HasDropShadow");
        }

        /// <summary>
        /// Generates the enum field.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateEnumField<T>(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                T value = (T)source.GetValue(property);
                GenerateEnumField(method, target, property.Name, typeof(T).Name, value.ToString());
            }
        }

        /// <summary>
        /// Generates the enum field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="typeName">Name of the type.</param>
        /// <param name="value">The value.</param>
        public static void GenerateEnumField(CodeMemberMethod method, CodeExpression target, string fieldName, string typeName, string value)
        {
            CodeFieldReferenceExpression fieldReference = new CodeFieldReferenceExpression(target, fieldName);
            CodeTypeReferenceExpression typeReference = new CodeTypeReferenceExpression(typeName);
            method.Statements.Add(new CodeAssignStatement(fieldReference, new CodeFieldReferenceExpression(typeReference, value)));
        }

        /// <summary>
        /// Generates the flag enum field.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateFlagEnumField<T>(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                T value = (T)source.GetValue(property);
                CodeFieldReferenceExpression fieldReference = new CodeFieldReferenceExpression(target, property.Name);
                CodeCastExpression castExpression = new CodeCastExpression(typeof(T), new CodePrimitiveExpression(Convert.ToInt32(value)));
                method.Statements.Add(new CodeAssignStatement(fieldReference, castExpression));
            }
        }

        /// <summary>
        /// Generates the field.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateField<T>(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            object localValue = source.ReadLocalValue(property);
            if (IsValidForFieldGenerator(localValue))
            {
                // the value of the XAML, not the coerced one: WPF coerces the SelectedIndex of a selector whose items
                // come from a binding to -1 while the generator reads the XAML (it selects the index when they arrive)
                T value = localValue is T ? (T)localValue : (T)source.GetValue(property);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), new CodePrimitiveExpression(value)));
            }
        }

        /// <summary>
        /// Generates the field double to float.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateFieldDoubleToFloat(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                double value = (double)source.GetValue(property);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), new CodePrimitiveExpression((float)value)));
            }
        }

        /// <summary>
        /// Generates the field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="value">The value.</param>
        public static void GenerateFieldNonGeneric(CodeMemberMethod method, CodeExpression target, string fieldName, object value)
        {
            method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, fieldName), new CodePrimitiveExpression(value)));
        }

        /// <summary>
        /// Generates the grid length field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateGridLengthField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                GridLength length = (GridLength)source.GetValue(property);
                CodeObjectCreateExpression lengthExpr = new CodeObjectCreateExpression(
                    "GridLength",
                    new CodePrimitiveExpression((float)length.Value),
                    new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("GridUnitType"), length.GridUnitType.ToString()));
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), lengthExpr));
            }
        }

        /// <summary>
        /// Generates the context menu of an element: a menu in the element is built in its own method, a menu from a
        /// resource of the file is the shared resource.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateContextMenuField(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (!IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                return;
            }

            ContextMenu menu = source.GetValue(property) as ContextMenu;
            if (menu == null)
            {
                return;
            }

            // a menu from a resource of the file is the shared resource, looked up from the element
            object key = FindResourceKey(menu);
            if (key != null)
            {
                method.Statements.Add(new CodeMethodInvokeExpression(target, "SetResourceReference",
                    new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("UIElement"), "ContextMenuProperty"),
                    GetResourceKeyExpression(key)));
                return;
            }

            FrameworkElement element = source as FrameworkElement;
            CodeMemberMethod menuMethod = new CodeMemberMethod();
            menuMethod.Attributes = MemberAttributes.Static | MemberAttributes.Private;
            menuMethod.ReturnType = new CodeTypeReference("ContextMenu");
            menuMethod.Name = "Get_" + element.Name + "_ContextMenu";
            parentClass.Members.Add(menuMethod);

            TypeGenerator generator = new TypeGenerator();
            CodeExpression menuExpr = generator.ProcessGenerators(menu, parentClass, menuMethod, false);
            menuMethod.Statements.Add(new CodeMethodReturnStatement(menuExpr));
            method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, "ContextMenu"),
                new CodeMethodInvokeExpression(null, menuMethod.Name)));
        }

        /// <summary>
        /// Generates the tool tip field.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateToolTipField(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                object toolTipValue = source.GetValue(property);
                ToolTip toolTip = toolTipValue as ToolTip;
                object content = toolTipValue;
                if (toolTip != null)
                {
                    content = toolTip.Content;
                }

                FrameworkElement elem = source as FrameworkElement;
                string variableName = "tt_" + elem.Name;
                CodeVariableDeclarationStatement variable = new CodeVariableDeclarationStatement(
                    "ToolTip", variableName, new CodeObjectCreateExpression("ToolTip"));
                method.Statements.Add(variable);
                var variableExpr = new CodeVariableReferenceExpression(variableName);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), variableExpr));

                if (toolTip != null)
                {
                    CodeComHelper.GenerateEnumField<PlacementMode>(method, variableExpr, toolTip, ToolTip.PlacementProperty);
                }

                if (content != null)
                {
                    CodeExpression contentExpr = null;
                    Type contentType = content.GetType();
                    if (contentType.IsPrimitive || content is string)
                    {
                        contentExpr = new CodePrimitiveExpression(content);
                    }
                    else if (contentType.IsSubclassOf(typeof(FrameworkElement)))
                    {
                        CodeMemberMethod initTemplateMethod = new CodeMemberMethod();
                        initTemplateMethod.Attributes = MemberAttributes.Static | MemberAttributes.Private;
                        initTemplateMethod.ReturnType = new CodeTypeReference("UIElement");
                        initTemplateMethod.Name = variableName + "_Method";

                        TypeGenerator generator = new TypeGenerator();
                        contentExpr = generator.ProcessGenerators(content, parentClass, initTemplateMethod, false);

                        if (initTemplateMethod.Statements.Count < 1)
                        {
                            contentExpr = new CodePrimitiveExpression(string.Empty);
                        }
                        else
                        {
                            CodeVariableDeclarationStatement firstStatement = initTemplateMethod.Statements[1] as CodeVariableDeclarationStatement;
                            CodeMethodReturnStatement returnInitTemplateMethod = new CodeMethodReturnStatement(new CodeVariableReferenceExpression(firstStatement.Name));
                            initTemplateMethod.Statements.Add(returnInitTemplateMethod);
                            parentClass.Members.Add(initTemplateMethod);

                            contentExpr = new CodeMethodInvokeExpression(null, initTemplateMethod.Name);
                        }
                    }

                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(variableExpr, "Content"), contentExpr));
                }
            }
        }

        /// <summary>
        /// Generates the thickness field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateThicknessField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                Thickness thickness = (Thickness)source.GetValue(property);
                CodeObjectCreateExpression thicknessExpr = new CodeObjectCreateExpression(
                        "Thickness",
                        new CodePrimitiveExpression((float)thickness.Left),
                        new CodePrimitiveExpression((float)thickness.Top),
                        new CodePrimitiveExpression((float)thickness.Right),
                        new CodePrimitiveExpression((float)thickness.Bottom));

                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), thicknessExpr));
            }
        }

        /// <summary>
        /// Generates the corner radius field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateCornerRadiusField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                CornerRadius radius = (CornerRadius)source.GetValue(property);
                CodeExpression radiusExpr = Values.CornerRadiusGeneratorValue.CreateExpression(radius);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), radiusExpr));
            }
        }

        /// <summary>
        /// Generates the font family field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateFontFamilyField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                FontFamily family = (FontFamily)source.GetValue(property);
                CodeObjectCreateExpression familyExpr = GenerateFontFamilyExpression(family);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), familyExpr));
            }
        }

        /// <summary>
        /// Generates the font family expression.
        /// </summary>
        /// <param name="family">The family.</param>
        /// <returns></returns>
        public static CodeObjectCreateExpression GenerateFontFamilyExpression(FontFamily family)
        {
            CodeObjectCreateExpression familyExpr = new CodeObjectCreateExpression("FontFamily", new CodePrimitiveExpression(family.Source));
            return familyExpr;
        }

        /// <summary>
        /// Generates the font style field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="fontStyle">The font style.</param>
        /// <param name="fontWeight">The font weight.</param>
        public static void GenerateFontStyleField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty fontStyle, DependencyProperty fontWeight)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(fontStyle)) || IsValidForFieldGenerator(source.ReadLocalValue(fontWeight)))
            {
                FontStyle style = (FontStyle)source.GetValue(fontStyle);
                FontWeight weight = (FontWeight)source.GetValue(fontWeight);
                CodeExpression styleExpr = GenerateFontStyleExpression(style, weight);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, fontStyle.Name), styleExpr));
            }
        }

        /// <summary>
        /// Generates the font weight field: the weight as its own property (it is also folded into FontStyle for
        /// controls, older libraries know only that).
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The font weight property.</param>
        public static void GenerateFontWeightField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                FontWeight weight = (FontWeight)source.GetValue(property);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), GenerateFontWeightExpression(weight)));
            }
        }

        /// <summary>
        /// Generates the font weight expression: a named weight of FontWeights, or the weight from its number.
        /// </summary>
        /// <param name="weight">The weight.</param>
        /// <returns></returns>
        public static CodeExpression GenerateFontWeightExpression(FontWeight weight)
        {
            string name;
            switch (weight.ToOpenTypeWeight())
            {
                case 100: name = "Thin"; break;
                case 200: name = "ExtraLight"; break;
                case 300: name = "Light"; break;
                case 400: name = "Normal"; break;
                case 500: name = "Medium"; break;
                case 600: name = "SemiBold"; break;
                case 700: name = "Bold"; break;
                case 800: name = "ExtraBold"; break;
                case 900: name = "Black"; break;
                case 950: name = "ExtraBlack"; break;
                default:
                    return new CodeMethodInvokeExpression(new CodeTypeReferenceExpression("FontWeight"), "FromOpenTypeWeight", new CodePrimitiveExpression(weight.ToOpenTypeWeight()));
            }

            return new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("FontWeights"), name);
        }

        /// <summary>
        /// The name of a type in generated code: text elements and markup are in a namespace the generated files do not
        /// import, they are written with it.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns></returns>
        public static string TypeReferenceName(Type type)
        {
            if (typeof(TextElement).IsAssignableFrom(type) || type == typeof(TextMarkup))
            {
                return "EmptyKeys.UserInterface.Documents." + type.Name;
            }

            return type.Name;
        }

        /// <summary>
        /// Generates the font style expression.
        /// </summary>
        /// <param name="style">The style.</param>
        /// <param name="weight">The weight.</param>
        /// <returns></returns>
        public static CodeExpression GenerateFontStyleExpression(FontStyle style, FontWeight weight)
        {
            // the same rule as FontManager.GetFont and FontWeight.IsBold: 600 and up is bold, Italic and Oblique are italic
            bool bold = IsBold(weight);
            bool italic = style != FontStyles.Normal;
            CodeTypeReferenceExpression type = new CodeTypeReferenceExpression("FontStyle");
            if (bold && italic)
            {
                return new CodeBinaryOperatorExpression(
                    new CodeFieldReferenceExpression(type, "Italic"),
                    CodeBinaryOperatorType.BitwiseOr,
                    new CodeFieldReferenceExpression(type, "Bold"));
            }

            return new CodeFieldReferenceExpression(type, bold ? "Bold" : italic ? "Italic" : "Regular");
        }

        /// <summary>
        /// Whether the weight uses the bold font, like <c>FontWeight.IsBold</c> in the library (600 and up).
        /// </summary>
        /// <param name="weight">The weight.</param>
        /// <returns></returns>
        public static bool IsBold(FontWeight weight)
        {
            return weight.ToOpenTypeWeight() >= 600;
        }

        /// <summary>
        /// Generates the brush field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateBrushField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                Brush brush = (Brush)source.GetValue(property);
                FrameworkElement elem = source as FrameworkElement;
                string brushVarName = string.Format("{0}_{1}", elem.Name, property.Name);
                CodeExpression brushExpr = GenerateBrushInstance(method, brush, brushVarName);
                if (brushExpr != null)
                {
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), brushExpr));

                    if (brush.Opacity != (double)Brush.OpacityProperty.DefaultMetadata.DefaultValue)
                    {
                        GenerateFieldNonGeneric(method, target, property.Name + ".Opacity", (float)brush.Opacity);
                    }
                }
            }
        }

        /// <summary>
        /// Generates the brush instance.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="brush">The brush.</param>
        /// <param name="variableName">Name of the variable.</param>
        /// <returns></returns>
        public static CodeExpression GenerateBrushInstance(CodeMemberMethod method, Brush brush, string variableName)
        {
            string brushTypeName = brush.GetType().Name;
            CodeExpression brushExpr = null;
            SolidColorBrush solid = brush as SolidColorBrush;
            if (solid != null)
            {
                CodeObjectCreateExpression colorExpr = new CodeObjectCreateExpression(
                    "ColorW",
                    new CodePrimitiveExpression(solid.Color.R),
                    new CodePrimitiveExpression(solid.Color.G),
                    new CodePrimitiveExpression(solid.Color.B),
                    new CodePrimitiveExpression(solid.Color.A));
                brushExpr = new CodeObjectCreateExpression(brushTypeName, colorExpr);
                return brushExpr;
            }

            LinearGradientBrush linear = brush as LinearGradientBrush;
            if (linear != null)
            {
                CodeVariableDeclarationStatement variable = new CodeVariableDeclarationStatement(
                    "LinearGradientBrush", variableName,
                    new CodeObjectCreateExpression(brushTypeName));
                method.Statements.Add(variable);
                brushExpr = new CodeVariableReferenceExpression(variableName);

                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(brushExpr, "StartPoint"),
                    new CodeObjectCreateExpression("PointF",
                        new CodePrimitiveExpression((float)linear.StartPoint.X),
                        new CodePrimitiveExpression((float)linear.StartPoint.Y))));

                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(brushExpr, "EndPoint"),
                    new CodeObjectCreateExpression("PointF",
                        new CodePrimitiveExpression((float)linear.EndPoint.X),
                        new CodePrimitiveExpression((float)linear.EndPoint.Y))));

                var spread = linear.SpreadMethod;
                CodeTypeReferenceExpression enumType = new CodeTypeReferenceExpression(spread.GetType().Name);
                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(brushExpr, "SpreadMethod"),
                    new CodeFieldReferenceExpression(enumType, spread.ToString())));

                foreach (var stop in linear.GradientStops)
                {
                    CodeMethodInvokeExpression gradientStop = new CodeMethodInvokeExpression(
                            brushExpr, "GradientStops.Add",
                            new CodeObjectCreateExpression("GradientStop",
                                new CodeObjectCreateExpression("ColorW",
                                    new CodePrimitiveExpression(stop.Color.R),
                                    new CodePrimitiveExpression(stop.Color.G),
                                    new CodePrimitiveExpression(stop.Color.B),
                                    new CodePrimitiveExpression(stop.Color.A)),
                                new CodePrimitiveExpression((float)stop.Offset)));
                    method.Statements.Add(gradientStop);
                }

                if (linear.MappingMode != BrushMappingMode.RelativeToBoundingBox)
                {
                    GenerateEnumField(method, brushExpr, "MappingMode", "BrushMappingMode", linear.MappingMode.ToString());
                }

                Transform relativeTransform = linear.RelativeTransform;
                if (relativeTransform != null && !relativeTransform.Value.IsIdentity)
                {
                    CodeExpression transformExpr = new Values.TransformGeneratorValue(relativeTransform.GetType()).Generate(null, method, relativeTransform, variableName + "_rt");
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(brushExpr, "RelativeTransform"), transformExpr));
                }

                return brushExpr;
            }

            RadialGradientBrush radial = brush as RadialGradientBrush;
            if (radial != null)
            {
                method.Statements.Add(new CodeVariableDeclarationStatement("RadialGradientBrush", variableName, new CodeObjectCreateExpression("RadialGradientBrush")));
                brushExpr = new CodeVariableReferenceExpression(variableName);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(brushExpr, "Center"),
                    new CodeObjectCreateExpression("PointF", new CodePrimitiveExpression((float)radial.Center.X), new CodePrimitiveExpression((float)radial.Center.Y))));
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(brushExpr, "GradientOrigin"),
                    new CodeObjectCreateExpression("PointF", new CodePrimitiveExpression((float)radial.GradientOrigin.X), new CodePrimitiveExpression((float)radial.GradientOrigin.Y))));
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(brushExpr, "RadiusX"), new CodePrimitiveExpression((float)radial.RadiusX)));
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(brushExpr, "RadiusY"), new CodePrimitiveExpression((float)radial.RadiusY)));
                GenerateEnumField(method, brushExpr, "SpreadMethod", "GradientSpreadMethod", radial.SpreadMethod.ToString());
                if (radial.MappingMode != BrushMappingMode.RelativeToBoundingBox)
                {
                    GenerateEnumField(method, brushExpr, "MappingMode", "BrushMappingMode", radial.MappingMode.ToString());
                }

                foreach (var stop in radial.GradientStops)
                {
                    method.Statements.Add(new CodeMethodInvokeExpression(brushExpr, "GradientStops.Add",
                        new CodeObjectCreateExpression("GradientStop",
                            new CodeObjectCreateExpression("ColorW",
                                new CodePrimitiveExpression(stop.Color.R),
                                new CodePrimitiveExpression(stop.Color.G),
                                new CodePrimitiveExpression(stop.Color.B),
                                new CodePrimitiveExpression(stop.Color.A)),
                            new CodePrimitiveExpression((float)stop.Offset))));
                }

                return brushExpr;
            }

            System.Windows.Media.ImageBrush image = brush as System.Windows.Media.ImageBrush;
            if (image != null)
            {
                brushExpr = GenerateImageBrush(method, variableName, brushTypeName, brushExpr, image);
                return brushExpr;
            }

            GenerateError(method, "Brush type not supported - " + brush.GetType());

            return brushExpr;
        }

        private static CodeExpression GenerateImageBrush(CodeMemberMethod method, string variableName, string brushTypeName, CodeExpression brushExpr, System.Windows.Media.ImageBrush image)
        {
            CodeVariableDeclarationStatement variable = new CodeVariableDeclarationStatement(
                "ImageBrush", variableName,
                new CodeObjectCreateExpression(brushTypeName));
            method.Statements.Add(variable);
            brushExpr = new CodeVariableReferenceExpression(variableName);

            BitmapImage bitmap = image.ImageSource as BitmapImage;
            if (bitmap != null)
            {
                GenerateBitmapImageField(method, brushExpr, image, bitmap.UriSource, variableName + "_bm", System.Windows.Media.ImageBrush.ImageSourceProperty);
            }

            if (BindingOperations.IsDataBound(image, System.Windows.Media.ImageBrush.ImageSourceProperty))
            {
                CodeComHelper.GenerateBindings(method, brushExpr, image, variableName);
            }

            GenerateEnumField<Stretch>(method, brushExpr, image, System.Windows.Media.ImageBrush.StretchProperty);
            GenerateEnumField<BrushMappingMode>(method, brushExpr, image, System.Windows.Media.ImageBrush.ViewboxUnitsProperty);
            GenerateFieldDoubleToFloat(method, brushExpr, image, Brush.OpacityProperty);
            GenerateRect(method, brushExpr, image, System.Windows.Media.ImageBrush.ViewboxProperty);

            GenerateAttachedProperties(method, brushExpr, image);

            return brushExpr;
        }

        private static void GenerateRect(CodeMemberMethod method, CodeExpression brushExpr, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                Rect value = (Rect)source.GetValue(property);

                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(brushExpr, "Viewbox"),
                    new CodeObjectCreateExpression("Rect",
                        new CodePrimitiveExpression((float)value.X),
                        new CodePrimitiveExpression((float)value.Y),
                        new CodePrimitiveExpression((float)value.Width),
                        new CodePrimitiveExpression((float)value.Height)
                        )));
            }
        }

        /// <summary>
        /// Generates the bitmap image.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="fieldReference">The field reference.</param>
        /// <param name="source">The source.</param>
        /// <param name="uriSource">The URI source.</param>
        /// <param name="variableName">Name of the variable.</param>
        /// <param name="property">The property.</param>
        public static void GenerateBitmapImageField(CodeMemberMethod method, CodeExpression fieldReference, DependencyObject source, Uri uriSource, string variableName, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                GenerateBitmapImageValue(method, uriSource, variableName);

                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(fieldReference, property.Name),
                    new CodeVariableReferenceExpression(variableName)));
            }
        }

        /// <summary>
        /// Generates the bitmap image value.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="uriSource">The URI source.</param>
        /// <param name="variableName">Name of the variable.</param>
        /// <returns></returns>
        public static CodeExpression GenerateBitmapImageValue(CodeMemberMethod method, Uri uriSource, string variableName)
        {
            string imageAsset;
            if (uriSource.IsAbsoluteUri)
            {
                imageAsset = uriSource.LocalPath;
            }
            else
            {
                imageAsset = uriSource.OriginalString;
            }

            string extension = Path.GetExtension(imageAsset);
            if (!ImageAssets.Instance.GenerateWithExtensions)
            {
                imageAsset = imageAsset.Replace(extension, string.Empty);
            }

            imageAsset = imageAsset.TrimStart(Path.DirectorySeparatorChar, '/');

            CodeVariableDeclarationStatement bitmapVariable = new CodeVariableDeclarationStatement(
                    "BitmapImage", variableName,
                    new CodeObjectCreateExpression("BitmapImage"));
            method.Statements.Add(bitmapVariable);

            method.Statements.Add(new CodeAssignStatement(
                new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(variableName), "TextureAsset"),
                new CodePrimitiveExpression(imageAsset)));

            ImageAssets.Instance.AddImage(imageAsset, extension);

            return new CodeVariableReferenceExpression(variableName);
        }

        /// <summary>
        /// The static member of the library that holds a routed command: a command of a command class is named like
        /// in WPF ("ApplicationCommands.Copy", "EditingCommands.Backspace"), a command of a control has the suffix
        /// Command ("ScrollBar.LineUpCommand", "Slider.DecreaseLargeCommand" for WPF's Slider.DecreaseLarge). Null for a
        /// command without a name or owner.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <returns>The member reference, or null.</returns>
        public static CodeExpression GetStaticCommandExpression(System.Windows.Input.RoutedCommand command)
        {
            if (command == null || string.IsNullOrEmpty(command.Name) || command.OwnerType == null)
            {
                return null;
            }

            // a static class (ApplicationCommands, EditingCommands) names its commands after them
            Type ownerType = command.OwnerType;
            string member = ownerType.IsAbstract && ownerType.IsSealed ? command.Name : command.Name + "Command";
            return new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(ownerType.Name), member);
        }

        /// <summary>
        /// Generates the error.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="errorText">The error text.</param>
        public static void GenerateError(CodeMemberMethod method, string errorText)
        {
            CodeSnippetStatement error = new CodeSnippetStatement("#error " + errorText);
            method.Statements.Add(error);
        }

        /// <summary>
        /// Generates the brush to color field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateBrushToColorField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                Brush brush = (Brush)source.GetValue(property);
                string brushTypeName = brush.GetType().Name;
                CodeObjectCreateExpression colorExpr = null;
                SolidColorBrush solid = brush as SolidColorBrush;
                if (solid != null)
                {
                    colorExpr = new CodeObjectCreateExpression(
                        "ColorW",
                        new CodePrimitiveExpression(solid.Color.R),
                        new CodePrimitiveExpression(solid.Color.G),
                        new CodePrimitiveExpression(solid.Color.B),
                        new CodePrimitiveExpression(solid.Color.A));
                }
                else
                {
                    string errorText = "Only Solid Color Brush is supported for Foreground.";
                    Console.WriteLine(errorText);
                    CodeSnippetStatement error = new CodeSnippetStatement("#error " + errorText);
                    method.Statements.Add(error);
                }

                if (colorExpr != null)
                {
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), colorExpr));
                }
            }
        }

        /// <summary>
        /// Determines whether [is valid for field generator] [the specified value].
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static bool IsValidForFieldGenerator(object value)
        {
            if (value != DependencyProperty.UnsetValue &&
                !IsResourceReferenceExpression(value) &&
                !(value is Expression))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Generates the bindings.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="sourceName">Name of the source.</param>
        /// <param name="bindingSource">The binding source.</param>
        /// <param name="setBindingSource">if set to <c>true</c> [set binding source].</param>
        public static void GenerateBindings(CodeMemberMethod method, CodeExpression target, DependencyObject source, string sourceName, CodeExpression bindingSource = null, bool setBindingSource = false)
        {
            LocalValueEnumerator enumerator = source.GetLocalValueEnumerator();
            while (enumerator.MoveNext())
            {
                LocalValueEntry entry = enumerator.Current;
                DependencyProperty property = entry.Property;
                if (BindingOperations.IsDataBound(source, property) || entry.Value is TemplateBindingExpression)
                {
                    BindingExpression commandBindingExpr = entry.Value as BindingExpression;
                    MultiBindingExpression multiBindingExpr = entry.Value as MultiBindingExpression;
                    TemplateBindingExpression templateBinding = entry.Value as TemplateBindingExpression;
                    if (commandBindingExpr != null || multiBindingExpr != null)
                    {
                        string varName = string.Format("{0}_{1}_{2}", "binding", sourceName, property.Name);
                        GeneratedBindingsMode generatedMode = (GeneratedBindingsMode)source.GetValue(GeneratedBindings.ModeProperty);

                        // the bindings of a MultiBinding find their sources like a binding of the target
                        CodeVariableReferenceExpression bindingVar;
                        if (commandBindingExpr != null)
                        {
                            bindingVar = GenerateBinding(method, commandBindingExpr.ParentBinding, varName, generatedMode);
                            bindingSource = GenerateBindingSource(method, bindingVar, commandBindingExpr.ParentBinding, source, bindingSource, setBindingSource);
                        }
                        else
                        {
                            CodeExpression multiSource = bindingSource;
                            bindingVar = GenerateMultiBinding(method, multiBindingExpr.ParentMultiBinding, varName, generatedMode,
                                (childVar, child) => GenerateBindingSource(method, childVar, child, source, multiSource, setBindingSource));
                        }

                        CodeTypeReferenceExpression typeReference = new CodeTypeReferenceExpression(TypeReferenceName(source.GetType()));
                        DependencyPropertyDescriptor dpd = DependencyPropertyDescriptor.FromProperty(property, source.GetType());
                        if (dpd != null && dpd.IsAttached)
                        {
                            string ownerName = TypeReferenceName(property.OwnerType);
                            typeReference = new CodeTypeReferenceExpression(ownerName);
                        }

                        CodeMethodInvokeExpression setBinding = new CodeMethodInvokeExpression(
                            target, "SetBinding", new CodeFieldReferenceExpression(typeReference, property.Name + "Property"), bindingVar);
                        method.Statements.Add(setBinding);
                    }
                    else if (templateBinding != null)
                    {
                        CodeVariableReferenceExpression bindingVar = new CodeVariableReferenceExpression(string.Format("{0}_{1}_{2}", "binding", sourceName, property.Name));
                        CodeTypeReference bindingClassRef = new CodeTypeReference("Binding");
                        CodeVariableDeclarationStatement bindingDecl = new CodeVariableDeclarationStatement(bindingClassRef, bindingVar.VariableName);
                        DependencyProperty sourceProperty = templateBinding.TemplateBindingExtension.Property;
                        // an attached property of the templated control ({TemplateBinding ScrollViewer.PanningMode}) is
                        // not a property of its type, the binding takes the property itself; the templated parent is a
                        // Control, whose own properties (Foreground, FontSize) keep their path, and a property only shared
                        // by AddOwner (MenuItem.Header is HeaderedContentControl.Header in WPF, a separate one in EK) too
                        bindingDecl.InitExpression = IsAttachedProperty(sourceProperty, typeof(Control)) && IsAttachableOnOwner(sourceProperty)
                            ? new CodeObjectCreateExpression("Binding", new CodeFieldReferenceExpression(
                                new CodeTypeReferenceExpression(TypeReferenceName(sourceProperty.OwnerType)), sourceProperty.Name + "Property"))
                            : new CodeObjectCreateExpression("Binding", new CodePrimitiveExpression(sourceProperty.Name));
                        method.Statements.Add(bindingDecl);

                        method.Statements.Add(new CodeAssignStatement(
                            new CodeFieldReferenceExpression(bindingVar, "Source"),
                            new CodeVariableReferenceExpression("parent")));

                        CodeTypeReferenceExpression typeReference = new CodeTypeReferenceExpression(TypeReferenceName(
                            IsAttachedProperty(property, source.GetType()) ? property.OwnerType : source.GetType()));
                        CodeMethodInvokeExpression setBinding = new CodeMethodInvokeExpression(
                            target, "SetBinding", new CodeFieldReferenceExpression(typeReference, property.Name + "Property"), bindingVar);
                        method.Statements.Add(setBinding);
                    }
                    else
                    {
                        GenerateError(method, string.Format("Type {0} is not supported", entry.Value.GetType()));
                    }
                }
            }
        }

        /// <summary>
        /// Generates the Source of a binding where the generated code gives it one: the DataContext of the binding
        /// source (setBindingSource), a new view model locator, the behavior of an action.
        /// </summary>
        /// <returns>The binding source, a new locator replaces it for the next bindings.</returns>
        private static CodeExpression GenerateBindingSource(CodeMemberMethod method, CodeVariableReferenceExpression bindingVar, Binding binding, DependencyObject source, CodeExpression bindingSource, bool setBindingSource)
        {
            if (setBindingSource && bindingSource != null)
            {
                var sourceStatement = new CodeAssignStatement(
                    new CodeFieldReferenceExpression(bindingVar, "Source"), new CodeFieldReferenceExpression(bindingSource, "DataContext"));
                method.Statements.Add(sourceStatement);
            }
            else if (binding.Source != null)
            {
                Type type = binding.Source.GetType();
                if (type.BaseType.Name.Contains("ViewModelLocatorBase"))
                {
                    bindingSource = new CodeObjectCreateExpression(type, new CodePrimitiveExpression(false));
                    var sourceStatement = new CodeAssignStatement(
                        new CodeFieldReferenceExpression(bindingVar, "Source"), bindingSource);
                    method.Statements.Add(sourceStatement);
                }
            }

            if (source is EmptyKeys.UserInterface.Designer.Interactions.Action && bindingSource != null)
            {
                // actions needs source set to its parent behavior, so we can find attached object for binding
                var sourceStatement = new CodeAssignStatement(
                new CodeFieldReferenceExpression(bindingVar, "Source"), bindingSource);
                method.Statements.Add(sourceStatement);
            }

            return bindingSource;
        }

        /// <summary>
        /// Generates a MultiBinding with its settings, its converter (a new instance of a type with the same name that
        /// implements the library's IMultiValueConverter) and its bindings.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="multiBinding">The MultiBinding.</param>
        /// <param name="varName">Name of the variable.</param>
        /// <param name="generatedMode">The generated mode of the bindings.</param>
        /// <param name="onBinding">Called with the variable of each binding before it is added.</param>
        /// <returns>The variable of the MultiBinding.</returns>
        public static CodeVariableReferenceExpression GenerateMultiBinding(CodeMemberMethod method, MultiBinding multiBinding, string varName, GeneratedBindingsMode generatedMode, Action<CodeVariableReferenceExpression, Binding> onBinding = null)
        {
            CodeVariableReferenceExpression multiVar = new CodeVariableReferenceExpression(varName);
            method.Statements.Add(new CodeVariableDeclarationStatement(new CodeTypeReference("MultiBinding"), varName, new CodeObjectCreateExpression("MultiBinding")));

            if (multiBinding.Mode != BindingMode.Default)
            {
                GenerateEnumField(method, multiVar, "Mode", "BindingMode", multiBinding.Mode.ToString());
            }

            GenerateBindingFallbackValue(method, multiVar, multiBinding.FallbackValue);
            GenerateBindingTargetNullValue(method, multiVar, multiBinding.TargetNullValue);
            GenerateBindingStringFormat(method, multiVar, multiBinding.StringFormat);
            if (multiBinding.Converter != null)
            {
                CodeExpression converter = GenerateConverterInstance(method, multiBinding.Converter, varName);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(multiVar, "Converter"), converter));
            }

            GenerateBindingConverterParameter(method, multiVar, multiBinding.ConverterParameter);
            GenerateBindingConverterCulture(method, multiVar, multiBinding.ConverterCulture);

            for (int i = 0; i < multiBinding.Bindings.Count; i++)
            {
                Binding binding = multiBinding.Bindings[i] as Binding;
                if (binding == null)
                {
                    GenerateWarning(method, "Only Binding is supported in a MultiBinding.");
                    continue;
                }

                CodeVariableReferenceExpression bindingVar = GenerateBinding(method, binding, varName + "_" + i, generatedMode);
                if (onBinding != null)
                {
                    onBinding(bindingVar, binding);
                }

                method.Statements.Add(new CodeMethodInvokeExpression(new CodePropertyReferenceExpression(multiVar, "Bindings"), "Add", bindingVar));
            }

            return multiVar;
        }

        private static void GenerateBindingFallbackValue(CodeMemberMethod method, CodeVariableReferenceExpression bindingVar, object fallBackValue)
        {
            if (fallBackValue == DependencyProperty.UnsetValue)
            {
                return;
            }

            if (fallBackValue != null && (fallBackValue.GetType().IsPrimitive || fallBackValue is string))
            {
                GenerateFieldNonGeneric(method, bindingVar, "FallbackValue", fallBackValue);
            }
            else
            {
                string warningText = "Only primitive types are supported for FallbackValue.";
                Console.WriteLine(warningText);
                CodeSnippetStatement warning = new CodeSnippetStatement("#warning " + warningText);
                method.Statements.Add(warning);
            }
        }

        // WPF keeps a TargetNullValue text as a string, the library converts it to the type of the target like WPF
        private static void GenerateBindingTargetNullValue(CodeMemberMethod method, CodeVariableReferenceExpression bindingVar, object targetNullValue)
        {
            if (targetNullValue == DependencyProperty.UnsetValue)
            {
                return;
            }

            if (targetNullValue == null || targetNullValue.GetType().IsPrimitive || targetNullValue is string)
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(bindingVar, "TargetNullValue"), new CodePrimitiveExpression(targetNullValue)));
            }
            else
            {
                string warningText = "Only primitive types are supported for TargetNullValue.";
                Console.WriteLine(warningText);
                method.Statements.Add(new CodeSnippetStatement("#warning " + warningText));
            }
        }

        private static void GenerateBindingStringFormat(CodeMemberMethod method, CodeVariableReferenceExpression bindingVar, string stringFormat)
        {
            if (string.IsNullOrEmpty(stringFormat))
            {
                return;
            }

            GenerateFieldNonGeneric(method, bindingVar, "StringFormat", stringFormat);

            // StringFormat="{StaticResource key}": the library reads the resource in the tree of the target, the
            // literal stays for a key it does not find
            string formatKey = FindResourceKey(stringFormat) as string;
            if (formatKey != null)
            {
                GenerateFieldNonGeneric(method, bindingVar, "StringFormatResourceKey", formatKey);
            }
        }

        private static void GenerateBindingConverterParameter(CodeMemberMethod method, CodeVariableReferenceExpression bindingVar, object converterParameter)
        {
            if (converterParameter == null)
            {
                return;
            }

            // a literal parameter is a string after XAML loading, a StaticResource parameter is the resource value
            CodeExpression parameter = GetSimpleValueExpression(converterParameter);
            if (parameter != null)
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(bindingVar, "ConverterParameter"), parameter));
            }
            else
            {
                GenerateWarning(method, "Only primitive types, strings and enums are supported for ConverterParameter.");
            }
        }

        private static void GenerateBindingConverterCulture(CodeMemberMethod method, CodeVariableReferenceExpression bindingVar, System.Globalization.CultureInfo culture)
        {
            if (culture != null)
            {
                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(bindingVar, "ConverterCulture"),
                    new CodeObjectCreateExpression("System.Globalization.CultureInfo", new CodePrimitiveExpression(culture.Name))));
            }
        }

        /// <summary>
        /// Generates the binding.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="binding">The binding.</param>
        /// <param name="varName">Name of the variable.</param>
        /// <param name="generatedMode">The generated mode.</param>
        /// <returns></returns>
        public static CodeVariableReferenceExpression GenerateBinding(CodeMemberMethod method, Binding binding, string varName, GeneratedBindingsMode generatedMode)
        {
            PropertyPath propertyPath = binding.Path;
            CodeVariableReferenceExpression bindingVar = new CodeVariableReferenceExpression(varName);
            CodeTypeReference bindingClassRef = new CodeTypeReference("Binding");
            CodeVariableDeclarationStatement bindingDecl = new CodeVariableDeclarationStatement(bindingClassRef, bindingVar.VariableName);

            bool isGenerated = false;
            if (propertyPath != null)
            {
                string path = propertyPath.Path;
                if (propertyPath.PathParameters != null && propertyPath.PathParameters.Count > 0)
                {
                    path = CreatePathFromParameters(propertyPath);
                }

                bindingDecl.InitExpression = new CodeObjectCreateExpression("Binding", new CodePrimitiveExpression(path));
                if (BindingGenerator.Instance.IsEnabled && generatedMode != GeneratedBindingsMode.Reflection)
                {
                    if (generatedMode != GeneratedBindingsMode.Manual)
                    {
                        isGenerated = BindingGenerator.Instance.GenerateBindingPath(propertyPath, generatedMode);
                    }
                    else
                    {
                        isGenerated = true;
                    }
                }
            }
            else
            {
                bindingDecl.InitExpression = new CodeObjectCreateExpression("Binding");
            }

            method.Statements.Add(bindingDecl);

            if (isGenerated)
            {
                GenerateFieldNonGeneric(method, bindingVar, "UseGeneratedBindings", true);
            }

            if (binding.Mode != BindingMode.Default)
            {
                GenerateEnumField(method, bindingVar, "Mode", "BindingMode", binding.Mode.ToString());
            }

            GenerateBindingFallbackValue(method, bindingVar, binding.FallbackValue);
            GenerateBindingTargetNullValue(method, bindingVar, binding.TargetNullValue);
            GenerateBindingStringFormat(method, bindingVar, binding.StringFormat);

            if (!string.IsNullOrEmpty(binding.ElementName))
            {
                GenerateFieldNonGeneric(method, bindingVar, "ElementName", binding.ElementName);
            }

            if (binding.RelativeSource != null)
            {
                GenerateRelativeSource(method, bindingVar, binding.RelativeSource);
            }

            if (binding.Converter != null)
            {
                CodeExpression converter = GenerateConverterInstance(method, binding.Converter, varName);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(bindingVar, "Converter"), converter));
            }

            GenerateBindingConverterParameter(method, bindingVar, binding.ConverterParameter);
            GenerateBindingConverterCulture(method, bindingVar, binding.ConverterCulture);

            return bindingVar;
        }

        /// <summary>
        /// A new instance of the converter's type with the properties set on it in XAML, the converter of a binding
        /// or of a resource dictionary. Like a brush or a geometry from a StaticResource it is created again at every
        /// use (XAML loading resolves the resource to the instance). The game needs a type with the same name and
        /// namespace that implements the library's IValueConverter (IMultiValueConverter for a MultiBinding).
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="converter">The converter (a WPF IValueConverter or IMultiValueConverter).</param>
        /// <param name="baseName">The base name of the variable.</param>
        /// <returns>The variable with the instance.</returns>
        public static CodeExpression GenerateConverterInstance(CodeMemberMethod method, object converter, string baseName)
        {
            return GenerateObjectInstance(method, converter, baseName + "_cv", "converter", "primitive types, strings and enums",
                (property, value) => GetSimpleValueExpression(value));
        }

        /// <summary>
        /// A new instance of the template selector's type with the properties set on it in XAML: data templates and
        /// primitive, string and enum values. Like a converter it is created again at every use. The game needs a type
        /// with the same name and namespace that derives from the library's DataTemplateSelector.
        /// </summary>
        /// <param name="parentClass">The class the template methods go to.</param>
        /// <param name="method">The method.</param>
        /// <param name="selector">The selector (a WPF DataTemplateSelector).</param>
        /// <param name="baseName">The base name of the variable.</param>
        /// <returns>The variable with the instance.</returns>
        public static CodeExpression GenerateTemplateSelectorInstance(CodeTypeDeclaration parentClass, CodeMemberMethod method, object selector, string baseName)
        {
            string variableName = baseName + "_ts";
            return GenerateObjectInstance(method, selector, variableName, "template selector", "data templates, primitive types, strings and enums",
                (property, value) => value is DataTemplate
                    ? GetValueExpression(parentClass, method, value, variableName + "_" + property.Name)
                    : GetSimpleValueExpression(value));
        }

        // a new instance of the object's type in a variable, with the values of its public properties that differ from
        // a new instance; a property whose value has no expression gets a warning
        private static CodeExpression GenerateObjectInstance(CodeMemberMethod method, object instance, string variableName, string kind, string supported,
            Func<PropertyInfo, object, CodeExpression> getValueExpression)
        {
            Type type = instance.GetType();
            CodeVariableReferenceExpression variable = new CodeVariableReferenceExpression(variableName);
            method.Statements.Add(new CodeVariableDeclarationStatement(type.FullName, variable.VariableName, new CodeObjectCreateExpression(type.FullName)));

            object defaults = null;
            try
            {
                defaults = Activator.CreateInstance(type);
            }
            catch (Exception)
            {
                GenerateWarning(method, string.Format("The {0} {1} has no parameterless constructor.", kind, type.FullName));
            }

            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!property.CanRead || !property.CanWrite || property.GetIndexParameters().Length > 0)
                {
                    continue;
                }

                object value = property.GetValue(instance);
                if (value == null || (defaults != null && object.Equals(value, property.GetValue(defaults))))
                {
                    continue;
                }

                CodeExpression valueExpression = getValueExpression(property, value);
                if (valueExpression == null)
                {
                    GenerateWarning(method, string.Format("Property {0} of the {1} {2} is not supported (only {3}).", property.Name, kind, type.FullName, supported));
                    continue;
                }

                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(variable, property.Name), valueExpression));
            }

            return variable;
        }

        /// <summary>
        /// The expression of a primitive, string or enum value, null for any other value.
        /// </summary>
        private static CodeExpression GetSimpleValueExpression(object value)
        {
            Type type = value.GetType();
            if (type.IsPrimitive || value is string)
            {
                return new CodePrimitiveExpression(value);
            }

            if (type.IsEnum)
            {
                return new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(type.Name), value.ToString());
            }

            return null;
        }

        private static void GenerateWarning(CodeMemberMethod method, string warningText)
        {
            Console.WriteLine(warningText);
            method.Statements.Add(new CodeSnippetStatement("#warning " + warningText));
        }

        /// <summary>
        /// The RelativeSource of a binding: the static Self and TemplatedParent instances, a new FindAncestor with
        /// the type by its name (the library type has the same name as the WPF or designer type) and the level when
        /// it is not the default. PreviousData is not supported.
        /// </summary>
        private static void GenerateRelativeSource(CodeMemberMethod method, CodeExpression bindingVar, RelativeSource relativeSource)
        {
            CodeFieldReferenceExpression field = new CodeFieldReferenceExpression(bindingVar, "RelativeSource");
            CodeTypeReferenceExpression type = new CodeTypeReferenceExpression("RelativeSource");
            switch (relativeSource.Mode)
            {
                case RelativeSourceMode.Self:
                    method.Statements.Add(new CodeAssignStatement(field, new CodePropertyReferenceExpression(type, "Self")));
                    break;

                case RelativeSourceMode.TemplatedParent:
                    method.Statements.Add(new CodeAssignStatement(field, new CodePropertyReferenceExpression(type, "TemplatedParent")));
                    break;

                case RelativeSourceMode.FindAncestor:
                    if (relativeSource.AncestorType == null)
                    {
                        GenerateWarning(method, "FindAncestor without AncestorType finds nothing.");
                    }

                    CodeExpression ancestorType = relativeSource.AncestorType != null
                        ? (CodeExpression)new CodeTypeOfExpression(relativeSource.AncestorType.Name)
                        : new CodePrimitiveExpression(null);
                    method.Statements.Add(new CodeAssignStatement(field, new CodeObjectCreateExpression(
                        "RelativeSource",
                        new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("RelativeSourceMode"), "FindAncestor"),
                        ancestorType,
                        new CodePrimitiveExpression(relativeSource.AncestorLevel))));
                    break;

                default:
                    GenerateWarning(method, string.Format("RelativeSource {0} is not supported.", relativeSource.Mode));
                    break;
            }
        }

        private static string CreatePathFromParameters(PropertyPath propertyPath)
        {
            string path = propertyPath.Path;
            for (int i = 0; i < propertyPath.PathParameters.Count; i++)
            {
                // an attached property keeps its parentheses with the library class that has it: the binding reads it
                // as a dependency property, "(InputDevices.ActiveInputDevice)"
                DependencyProperty dependencyProperty = propertyPath.PathParameters[i] as DependencyProperty;
                if (dependencyProperty != null)
                {
                    path = path.Replace(string.Format("({0})", i),
                        string.Format("({0}.{1})", LibraryOwnerType(dependencyProperty).Name, dependencyProperty.Name));
                    continue;
                }

                PropertyInfo parameter = propertyPath.PathParameters[i] as PropertyInfo;
                if (parameter == null)
                {
                    continue;
                }

                path = path.Replace(string.Format("({0})", i), parameter.Name);
            }

            return path;
        }

        /// <summary>
        /// Generates the resource references.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        public static void GenerateResourceReferences(CodeMemberMethod method, CodeExpression target, DependencyObject source)
        {
            LocalValueEnumerator enumerator = source.GetLocalValueEnumerator();
            while (enumerator.MoveNext())
            {
                LocalValueEntry entry = enumerator.Current;
                DependencyProperty property = entry.Property;
                object resourceKey = GetResourceReferenceKey(entry.Value);
                if (resourceKey != null)
                {
                    CodeTypeReferenceExpression typeReference = new CodeTypeReferenceExpression(TypeReferenceName(source.GetType()));
                    DependencyPropertyDescriptor dpd = DependencyPropertyDescriptor.FromProperty(property, source.GetType());
                    if (dpd != null && dpd.IsAttached)
                    {
                        typeReference = new CodeTypeReferenceExpression(TypeReferenceName(property.OwnerType));
                    }

                    CodeMethodInvokeExpression setResourceReference = new CodeMethodInvokeExpression(
                        target, "SetResourceReference",
                        new CodeFieldReferenceExpression(typeReference, property.Name + "Property"),
                        new CodePrimitiveExpression(resourceKey));

                    method.Statements.Add(setResourceReference);
                }
            }
        }

        /// <summary>
        /// The resource key of a DynamicResource value (WPF's ResourceReferenceExpression), null for other values.
        /// </summary>
        internal static object GetResourceReferenceKey(object value)
        {
            if (!IsResourceReferenceExpression(value))
            {
                return null;
            }

            return value.GetType().GetProperty(ResourceKeyPropertyName).GetValue(value);
        }

        /// <summary>
        /// The key of the resource whose value is this very instance, null when no resource has it. A StaticResource
        /// gives the resource's own object, a literal is a new one with maybe the same text (Tools\WpfBinding). The
        /// library looks the key up from the target, so the nearest resource with the key wins, like in WPF.
        /// </summary>
        internal static object FindResourceKey(object value)
        {
            if (fileResourceKeys == null)
            {
                fileResourceKeys = new Dictionary<object, object>(ReferenceComparer.Instance);
                ResourceDictionary rootDictionary = resourceScopeRoot as ResourceDictionary;
                if (rootDictionary != null)
                {
                    AddResourceKeys(rootDictionary);
                }
                else if (resourceScopeRoot is DependencyObject)
                {
                    // the logical tree: template content has no logical parent, its resources are in the file too
                    Stack<DependencyObject> elements = new Stack<DependencyObject>();
                    elements.Push((DependencyObject)resourceScopeRoot);
                    while (elements.Count > 0)
                    {
                        DependencyObject element = elements.Pop();
                        AddResourceKeys(GetResources(element));
                        foreach (object child in LogicalTreeHelper.GetChildren(element))
                        {
                            DependencyObject childObject = child as DependencyObject;
                            if (childObject != null)
                            {
                                elements.Push(childObject);
                            }
                        }
                    }
                }
            }

            object key;
            return fileResourceKeys.TryGetValue(value, out key) ? key : null;
        }

        private static void AddResourceKeys(ResourceDictionary dictionary)
        {
            if (dictionary == null)
            {
                return;
            }

            foreach (object key in dictionary.Keys)
            {
                object resource = dictionary[key];
                if (resource != null && !fileResourceKeys.ContainsKey(resource))
                {
                    fileResourceKeys.Add(resource, key);
                }
            }

            foreach (ResourceDictionary merged in dictionary.MergedDictionaries)
            {
                AddResourceKeys(merged);
            }
        }

        /// <summary>
        /// Compares objects by identity, a resource value is found as the very instance (not an equal string).
        /// </summary>
        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            public static readonly ReferenceComparer Instance = new ReferenceComparer();

            public new bool Equals(object x, object y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(object obj)
            {
                return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
            }
        }

        private static ResourceDictionary GetResources(DependencyObject element)
        {
            FrameworkElement frameworkElement = element as FrameworkElement;
            if (frameworkElement != null)
            {
                return frameworkElement.Resources;
            }

            FrameworkContentElement contentElement = element as FrameworkContentElement;
            return contentElement != null ? contentElement.Resources : null;
        }

        private static bool IsResourceReferenceExpression(object value)
        {
            Expression exp = value as Expression;
            if (exp != null)
            {
                Type valueType = exp.GetType();
                string name = valueType.Name;
                if (name == ResourceReferenceExpressionTypeName)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The steps of a path made of type qualified properties and indexes, like
        /// (UIElement.RenderTransform).(TransformGroup.Children)[3].(TranslateTransform.X) (WPF stores it as (0).(1)[3].(2)
        /// with the properties as parameters): the properties and the indexes, null for a path of another form.
        /// </summary>
        private static List<CodeExpression> GetPropertyPathExpressions(PropertyPath path)
        {
            List<CodeExpression> steps = new List<CodeExpression>();
            foreach (string part in path.Path.Split('.'))
            {
                Match match = Regex.Match(part, @"^\((\d+)\)((?:\[\d+\])*)$");
                if (!match.Success)
                {
                    return null;
                }

                int parameter = int.Parse(match.Groups[1].Value);
                DependencyProperty dependencyProperty = parameter < path.PathParameters.Count ? path.PathParameters[parameter] as DependencyProperty : null;
                if (dependencyProperty == null)
                {
                    return null;
                }

                steps.Add(new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(dependencyProperty.OwnerType.Name), dependencyProperty.Name + "Property"));
                foreach (Match indexer in Regex.Matches(match.Groups[2].Value, @"\[(\d+)\]"))
                {
                    steps.Add(new CodePrimitiveExpression(int.Parse(indexer.Groups[1].Value)));
                }
            }

            return steps;
        }

        /// <summary>
        /// Generates the attached properties.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="propertyParentTypeName">Name of the property parent type.</param>
        public static void GenerateAttachedProperties(CodeMemberMethod method, CodeExpression target, DependencyObject source, string propertyParentTypeName = null)
        {
            List<DependencyProperty> attachedProperties = GetAttachedProperties(source);
            foreach (var property in attachedProperties)
            {
                if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
                {
                    if (supportedAttachedProperties.Contains(property.Name))
                    {
                        object value = source.GetValue(property);
                        CodeTypeReferenceExpression typeReference = new CodeTypeReferenceExpression(TypeReferenceName(property.OwnerType));
                        FrameworkElement elem = source as FrameworkElement;
                        SoundSourceCollection sounds = value as SoundSourceCollection;
                        EmptyKeys.UserInterface.Designer.Input.InputMap inputMap = value as EmptyKeys.UserInterface.Designer.Input.InputMap;
                        if (controlProperties.Contains(property.Name))
                        {
                            // a property of the library control that the WPF control does not have: the designer has
                            // it as an attached property, the library as a property of the control (no static setter)
                            string baseName = (elem != null && !string.IsNullOrEmpty(elem.Name) ? elem.Name : "e") + "_" + property.Name;
                            CodeExpression valueExpression = GetValueExpression(null, method, value, baseName);
                            if (valueExpression != null)
                            {
                                method.Statements.Add(new CodeMethodInvokeExpression(target, "SetValue",
                                    new CodeFieldReferenceExpression(typeReference, property.Name + "Property"), valueExpression));
                            }
                            else
                            {
                                GenerateError(method, property.Name + " value type unknown - " + value.GetType());
                            }
                        }
                        else if (inputMap != null)
                        {
                            // a map resource of the file is the shared resource (it is changed in place), looked up
                            // from the element
                            object key = FindResourceKey(inputMap);
                            if (key != null)
                            {
                                method.Statements.Add(new CodeMethodInvokeExpression(target, "SetResourceReference",
                                    new CodeFieldReferenceExpression(typeReference, property.Name + "Property"), GetResourceKeyExpression(key)));
                            }
                            else
                            {
                                CodeExpression mapExpression = Values.InputMapGeneratorValue.GenerateMap(method, inputMap, elem != null ? elem.Name : "e", target);
                                method.Statements.Add(new CodeMethodInvokeExpression(typeReference, "Set" + property.Name, target, mapExpression));
                            }
                        }
                        else if (sounds != null && sounds.Count > 0)
                        {
                            string collVar = elem.Name + "_sounds";
                            CodeVariableDeclarationStatement collection =
                                    new CodeVariableDeclarationStatement("var", collVar, new CodeMethodInvokeExpression(typeReference, "Get" + property.Name, target));
                            method.Statements.Add(collection);
                            GenerateSoundSources(method, sounds, collVar);
                        }
                        else if (value is PropertyPath)
                        {
                            var path = value as PropertyPath;

                            CodeMethodInvokeExpression setValue = null;
                            if (path.PathParameters.Count == 0)
                            {
                                setValue = new CodeMethodInvokeExpression(typeReference, "Set" + property.Name, target,
                                    new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(propertyParentTypeName), path.Path + "Property"));
                            }
                            else
                            {
                                List<CodeExpression> pathProperties = GetPropertyPathExpressions(path);
                                if (pathProperties != null)
                                {
                                    pathProperties.Insert(0, target);
                                    setValue = new CodeMethodInvokeExpression(typeReference, "Set" + property.Name, pathProperties.ToArray());
                                }
                                else
                                {
                                    CodeComHelper.GenerateError(method, "Event Trigger property not resolved");
                                }
                            }

                            if (setValue != null)
                            {
                                method.Statements.Add(setValue);
                            }
                        }
                        else if (value.GetType().IsEnum)
                        {
                            CodeTypeReferenceExpression enumType = new CodeTypeReferenceExpression(value.GetType().Name);
                            CodeMethodInvokeExpression setValue = new CodeMethodInvokeExpression(
                                typeReference, "Set" + property.Name, target,
                                new CodeFieldReferenceExpression(enumType, value.ToString()));
                            method.Statements.Add(setValue);
                        }
                        else if (value is Color)
                        {
                            Color valueColor = (Color)value;

                            CodeMethodInvokeExpression setValue = new CodeMethodInvokeExpression(
                                typeReference, "Set" + property.Name, target,
                                new CodeObjectCreateExpression("ColorW",
                                    new CodePrimitiveExpression(valueColor.R),
                                    new CodePrimitiveExpression(valueColor.G),
                                    new CodePrimitiveExpression(valueColor.B),
                                    new CodePrimitiveExpression(valueColor.A)));
                            method.Statements.Add(setValue);
                        }
                        else
                        {
                            if (value is double)
                            {
                                value = Convert.ToSingle(value);
                            }

                            CodeMethodInvokeExpression setValue = new CodeMethodInvokeExpression(
                                typeReference, "Set" + property.Name, target,
                                new CodePrimitiveExpression(value));
                            method.Statements.Add(setValue);
                        }
                    }
                    else if (!ignoredProperties.Contains(property.Name))
                    {
                        string warningText = property.Name + " attached property not supported.";
                        Console.WriteLine(warningText);
                        CodeSnippetStatement warning = new CodeSnippetStatement("#warning " + warningText);
                        method.Statements.Add(warning);
                    }
                }
            }

        }

        /// <summary>
        /// Generates the sound sources.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="sounds">The sounds.</param>
        /// <param name="collVar">The coll variable.</param>
        public static void GenerateSoundSources(CodeMemberMethod method, SoundSourceCollection sounds, string collVar)
        {
            foreach (var sound in sounds)
            {
                var soundSource = GenerateSoundSource(method, sound);
                CodeMethodInvokeExpression addSound = new CodeMethodInvokeExpression(new CodeVariableReferenceExpression(collVar), "Add", soundSource);
                method.Statements.Add(addSound);
            }
        }

        /// <summary>
        /// Generates the sound source.
        /// </summary>
        /// <param name="method">The method.</param>        
        /// <param name="sound">The sound.</param>
        public static CodeSnippetExpression GenerateSoundSource(CodeMemberMethod method, SoundSource sound)
        {
            CodeSnippetExpression expression = new CodeSnippetExpression(
                string.Format("new SoundSource {{ SoundType = SoundType.{0}, SoundAsset = \"{1}\", Volume = {2}f }}", sound.SoundType, sound.SoundAsset, sound.Volume));

            method.Statements.Add(new CodeMethodInvokeExpression(
                new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("SoundManager"), "Instance"),
                "AddSound",
                new CodePrimitiveExpression(sound.SoundAsset)));

            return expression;
        }

        private static bool IsAttachedProperty(DependencyProperty property, Type targetType)
        {
            DependencyPropertyDescriptor descriptor = DependencyPropertyDescriptor.FromProperty(property, targetType);
            return descriptor != null && descriptor.IsAttached;
        }

        private static bool IsAttachableOnOwner(DependencyProperty property)
        {
            return property.OwnerType.GetMethod("Get" + property.Name, BindingFlags.Public | BindingFlags.Static) != null;
        }

        private static List<DependencyProperty> GetAttachedProperties(DependencyObject obj)
        {
            List<DependencyProperty> result = new List<DependencyProperty>();

            foreach (PropertyDescriptor pd in TypeDescriptor.GetProperties(obj,
                new Attribute[] { new PropertyFilterAttribute(PropertyFilterOptions.All) }))
            {
                DependencyPropertyDescriptor dpd = DependencyPropertyDescriptor.FromProperty(pd);

                if (dpd != null && dpd.IsAttached)
                {
                    result.Add(dpd.DependencyProperty);
                }
            }

            return result;
        }

        /// <summary>
        /// Generates the template style field.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateTemplateStyleField(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            GenerateTemplateStyleField(parentClass, method, target, source, property, ((FrameworkElement)source).Name);
        }

        /// <summary>
        /// Generates the template style field.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        /// <param name="name">The name.</param>
        public static void GenerateTemplateStyleField(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property, string name)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                object value = source.GetValue(property);
                CodeExpression valueExpr = GetValueExpression(parentClass, method, value, name);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), valueExpr));

                // the fonts of the triggers of the style of the element (its setters are in the values of the element)
                FontGenerator.Instance.AddStyleFonts(value as Style, source);
            }
        }

        /// <summary>
        /// Gets the resource key expression.
        /// </summary>
        /// <param name="resourceKey">The resource key.</param>
        /// <returns></returns>
        public static CodeExpression GetResourceKeyExpression(object resourceKey)
        {
            CodeExpression keyExpression = null;
            Type resourceKeyType = resourceKey.GetType();
            if (resourceKeyType.IsPrimitive || resourceKeyType == typeof(string))
            {
                keyExpression = new CodePrimitiveExpression(resourceKey);
            }
            else if (resourceKeyType == typeof(DataTemplateKey))
            {
                DataTemplateKey dataTemplateKey = resourceKey as DataTemplateKey;
                keyExpression = new CodeTypeOfExpression(((Type)dataTemplateKey.DataType).FullName);
            }
            else if (resourceKey is Type)
            {
                Type type = resourceKey as Type;
                keyExpression = new CodeTypeOfExpression(type.Name);
            }

            return keyExpression;
        }

        /// <summary>
        /// Gets the value expression.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="value">The value.</param>
        /// <param name="baseName">Name of the base.</param>
        /// <param name="dictionary">The dictionary.</param>
        /// <returns></returns>
        public static CodeExpression GetValueExpression(CodeTypeDeclaration parentClass, CodeMemberMethod method, object value, string baseName, ResourceDictionary dictionary = null)
        {
            ValueGenerator generator = new ValueGenerator();
            CodeExpression valueExpression = generator.ProcessGenerators(parentClass, method, value, baseName, dictionary);
            return valueExpression;
        }

        /// <summary>
        /// Generates the template.
        /// </summary>
        /// <param name="classType">Type of the class.</param>
        /// <param name="initMethod">The initialize method.</param>
        /// <param name="content">The content.</param>
        /// <param name="templateVariableName">Name of the template variable.</param>
        /// <returns></returns>
        public static string GenerateTemplate(CodeTypeDeclaration classType, CodeMemberMethod initMethod, DependencyObject content, string templateVariableName)
        {
            CodeMemberMethod initTemplateMethod = new CodeMemberMethod();
            initTemplateMethod.Attributes = MemberAttributes.Static | MemberAttributes.Private;
            initTemplateMethod.ReturnType = new CodeTypeReference("UIElement");
            initTemplateMethod.Name = templateVariableName + "Method";
            initTemplateMethod.Parameters.Add(new CodeParameterDeclarationExpression("UIElement", "parent"));
            TypeGenerator generator = new TypeGenerator();
            generator.ProcessGenerators(content, classType, initTemplateMethod, false);
            if (initTemplateMethod.Statements.Count < 2)
            {
                return string.Empty;
            }

            classType.Members.Add(initTemplateMethod);
            CodeVariableDeclarationStatement firstStatement = initTemplateMethod.Statements[1] as CodeVariableDeclarationStatement;
            initTemplateMethod.Statements.Insert(2, new CodeAssignStatement(
                new CodeFieldReferenceExpression(
                    new CodeVariableReferenceExpression(firstStatement.Name), "Parent"), new CodeVariableReferenceExpression("parent")));

            string creator = templateVariableName + "Func";
            initMethod.Statements.Add(new CodeSnippetStatement(string.Format("            Func<UIElement, UIElement> {0} = {1};", creator, initTemplateMethod.Name)));

            CodeMethodReturnStatement returnInitTemplateMethod = new CodeMethodReturnStatement(new CodeVariableReferenceExpression(firstStatement.Name));
            initTemplateMethod.Statements.Add(returnInitTemplateMethod);
            return creator;
        }

        /// <summary>
        /// Generates the triggers.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="variableName">Name of the variable.</param>
        /// <param name="targetType">Type of the target.</param>
        /// <param name="triggers">The triggers.</param>
        public static void GenerateTriggers(CodeTypeDeclaration parentClass, CodeMemberMethod method, string variableName, Type targetType, TriggerCollection triggers)
        {
            HashSet<string> outerNames = EnterBeginStoryboardScope(triggers);
            try
            {
                GenerateTriggersInScope(parentClass, method, variableName, targetType, triggers);
            }
            finally
            {
                beginStoryboardNames = outerNames;
            }
        }

        // the names of the BeginStoryboard actions of the triggers being generated (a style, template or element): the
        // BeginStoryboardName of a StopStoryboard, RemoveStoryboard, PauseStoryboard or ResumeStoryboard names one of them
        [ThreadStatic]
        private static HashSet<string> beginStoryboardNames;

        /// <summary>
        /// Makes the BeginStoryboard actions of the triggers the ones the controlling actions name, until the returned
        /// names of the outer triggers are restored.
        /// </summary>
        /// <param name="triggers">The triggers of a style, template or element.</param>
        /// <returns>The names of the outer triggers.</returns>
        public static HashSet<string> EnterBeginStoryboardScope(IEnumerable<System.Windows.TriggerBase> triggers)
        {
            HashSet<string> outerNames = beginStoryboardNames;
            HashSet<string> names = new HashSet<string>();
            foreach (System.Windows.TriggerBase trigger in triggers)
            {
                System.Windows.EventTrigger eventTrigger = trigger as System.Windows.EventTrigger;
                AddBeginStoryboardNames(names, eventTrigger != null ? eventTrigger.Actions : null);
                AddBeginStoryboardNames(names, trigger.EnterActions);
                AddBeginStoryboardNames(names, trigger.ExitActions);
            }

            beginStoryboardNames = names;
            return outerNames;
        }

        /// <summary>
        /// Restores the names of the outer triggers (EnterBeginStoryboardScope).
        /// </summary>
        /// <param name="outerNames">The names EnterBeginStoryboardScope returned.</param>
        public static void ExitBeginStoryboardScope(HashSet<string> outerNames)
        {
            beginStoryboardNames = outerNames;
        }

        private static void AddBeginStoryboardNames(HashSet<string> names, IList<System.Windows.TriggerAction> actions)
        {
            if (actions == null)
            {
                return;
            }

            foreach (System.Windows.TriggerAction action in actions)
            {
                BeginStoryboard beginStoryboard = action as BeginStoryboard;
                if (beginStoryboard != null && !string.IsNullOrEmpty(beginStoryboard.Name))
                {
                    names.Add(beginStoryboard.Name);
                }
            }
        }

        private static void GenerateTriggersInScope(CodeTypeDeclaration parentClass, CodeMemberMethod method, string variableName, Type targetType, TriggerCollection triggers)
        {
            int triggerIndex = 0;
            foreach (var triggerBase in triggers)
            {
                Trigger trigger = triggerBase as Trigger;
                if (trigger != null)
                {
                    GenerateTrigger(parentClass, method, variableName, targetType, triggerIndex, trigger);
                    triggerIndex++;
                    continue;
                }

                System.Windows.EventTrigger eventTrigger = triggerBase as System.Windows.EventTrigger;
                if (eventTrigger != null)
                {
                    GenerateEventTrigger(parentClass, method, targetType.Name, null, variableName, triggerIndex, eventTrigger);
                    triggerIndex++;
                    continue;
                }

                MultiTrigger multiTrigger = triggerBase as MultiTrigger;
                if (multiTrigger != null)
                {
                    GenerateMultiTrigger(parentClass, method, variableName, targetType, triggerIndex, multiTrigger);
                    triggerIndex++;
                    continue;
                }

                DataTrigger dataTrigger = triggerBase as DataTrigger;
                if (dataTrigger != null)
                {
                    GenerateDataTrigger(parentClass, method, variableName, targetType, triggerIndex, dataTrigger);
                    triggerIndex++;
                    continue;
                }

                MultiDataTrigger multiDataTrigger = triggerBase as MultiDataTrigger;
                if (multiDataTrigger != null)
                {
                    GenerateMultiDataTrigger(parentClass, method, variableName, targetType, triggerIndex, multiDataTrigger);
                    triggerIndex++;
                    continue;
                }

                string errorText = string.Format("Trigger type {0} not supported.", triggerBase.GetType().Name);
                Console.WriteLine(errorText);
                GenerateError(method, errorText);
            }
        }

        // the class that names the property of a trigger or a condition: the target type, or with a SourceName the owner
        // of the property (the property belongs to the named template element, whose type is not known here); an
        // attached property is named by its owner class (InputDevices.ActiveInputDeviceProperty)
        private static string ConditionOwnerName(Type targetType, string sourceName, DependencyProperty property)
        {
            if (string.IsNullOrEmpty(sourceName) && targetType != null)
            {
                DependencyPropertyDescriptor descriptor = DependencyPropertyDescriptor.FromProperty(property, targetType);
                if (descriptor == null || !descriptor.IsAttached)
                {
                    return targetType.Name;
                }
            }

            return LibraryOwnerType(property).Name;
        }

        // the WPF owner type of a property named by the library class that has it: the generated code names it as a
        // static field of that class (inherited fields too, Panel.BackgroundProperty is Control.BackgroundProperty)
        private static Type LibraryOwnerType(DependencyProperty property)
        {
            Type owner = property.OwnerType;
            if (owner == typeof(TextElement))
            {
                return typeof(TextBlock);
            }

            if (owner == typeof(FrameworkElement))
            {
                return typeof(UIElement);
            }

            // WPF ButtonBase is the library's Button
            if (owner == typeof(System.Windows.Controls.Primitives.ButtonBase))
            {
                return typeof(Button);
            }

            return owner;
        }

        private static void GenerateSourceName(CodeMemberMethod method, string variableName, string sourceName)
        {
            if (string.IsNullOrEmpty(sourceName))
            {
                return;
            }

            method.Statements.Add(new CodeAssignStatement(
                new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(variableName), "SourceName"),
                new CodePrimitiveExpression(sourceName)));
        }

        private static void GenerateMultiTrigger(CodeTypeDeclaration parentClass, CodeMemberMethod method, string parentName, Type targetType, int triggerIndex, MultiTrigger trigger)
        {
            string triggerVarName = parentName + "_MT_" + triggerIndex;
            CodeVariableDeclarationStatement triggerVar =
                new CodeVariableDeclarationStatement("MultiTrigger", triggerVarName, new CodeObjectCreateExpression("MultiTrigger"));
            method.Statements.Add(triggerVar);

            for (int i = 0; i < trigger.Conditions.Count; i++)
            {
                var condition = trigger.Conditions[i];
                string conditionVarName = triggerVarName + "_C_" + i;
                CodeVariableDeclarationStatement conditionVar =
                    new CodeVariableDeclarationStatement("TriggerCondition", conditionVarName, new CodeObjectCreateExpression("TriggerCondition"));
                method.Statements.Add(conditionVar);

                CodeAssignStatement triggerProperty = new CodeAssignStatement(
                new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(conditionVarName), "Property"),
                new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(ConditionOwnerName(targetType, condition.SourceName, condition.Property)),
                    condition.Property.Name + "Property"));
                method.Statements.Add(triggerProperty);
                GenerateSourceName(method, conditionVarName, condition.SourceName);

                CodeExpression triggerValueExpr = GetValueExpression(parentClass, method, condition.Value, conditionVarName);

                CodeAssignStatement triggerValue = new CodeAssignStatement(
                    new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(conditionVarName), "Value"),
                    triggerValueExpr);
                method.Statements.Add(triggerValue);

                CodeMethodInvokeExpression addCondition = new CodeMethodInvokeExpression(
                        new CodeVariableReferenceExpression(triggerVarName), "Conditions.Add", new CodeVariableReferenceExpression(conditionVarName));
                method.Statements.Add(addCondition);
            }
            

            int setterIndex = 0;
            foreach (var setterBase in trigger.Setters)
            {
                Setter setter = setterBase as Setter;
                if (setter != null)
                {
                    string setterVarName = triggerVarName + "_S_" + setterIndex;

                    GenerateSetter(parentClass, method, targetType, setter, setterVarName);

                    CodeMethodInvokeExpression addSetter = new CodeMethodInvokeExpression(
                        new CodeVariableReferenceExpression(triggerVarName), "Setters.Add", new CodeVariableReferenceExpression(setterVarName));
                    method.Statements.Add(addSetter);

                    setterIndex++;
                }
                else
                {
                    string errorText = string.Format("Setter type {0} not supported.", setterBase.GetType().Name);
                    Console.WriteLine(errorText);

                    CodeSnippetStatement error = new CodeSnippetStatement("#error " + errorText);
                    method.Statements.Add(error);
                }
            }

            GenerateEnterExitActions(parentClass, method, triggerVarName, trigger, targetType.Name);

            CodeMethodInvokeExpression addTrigger = new CodeMethodInvokeExpression(
                        new CodeVariableReferenceExpression(parentName), "Triggers.Add", new CodeVariableReferenceExpression(triggerVarName));
            method.Statements.Add(addTrigger);
        }

        private static void GenerateDataTrigger(CodeTypeDeclaration parentClass, CodeMemberMethod method, string parentName, Type targetType, int triggerIndex, DataTrigger trigger)
        {
            string triggerVarName = parentName + "_DT_" + triggerIndex;
            CodeVariableReferenceExpression triggerVar = new CodeVariableReferenceExpression(triggerVarName);
            method.Statements.Add(new CodeVariableDeclarationStatement("DataTrigger", triggerVarName, new CodeObjectCreateExpression("DataTrigger")));
            GenerateDataCondition(parentClass, method, triggerVar, trigger.Binding, trigger.Value, triggerVarName);
            GenerateTriggerSetters(parentClass, method, targetType, triggerVarName, trigger.Setters);
            GenerateEnterExitActions(parentClass, method, triggerVarName, trigger, targetType.Name);
            method.Statements.Add(new CodeMethodInvokeExpression(new CodeVariableReferenceExpression(parentName), "Triggers.Add", triggerVar));
        }

        private static void GenerateMultiDataTrigger(CodeTypeDeclaration parentClass, CodeMemberMethod method, string parentName, Type targetType, int triggerIndex, MultiDataTrigger trigger)
        {
            string triggerVarName = parentName + "_MDT_" + triggerIndex;
            CodeVariableReferenceExpression triggerVar = new CodeVariableReferenceExpression(triggerVarName);
            method.Statements.Add(new CodeVariableDeclarationStatement("MultiDataTrigger", triggerVarName, new CodeObjectCreateExpression("MultiDataTrigger")));
            for (int i = 0; i < trigger.Conditions.Count; i++)
            {
                Condition condition = trigger.Conditions[i];
                string conditionVarName = triggerVarName + "_C_" + i;
                CodeVariableReferenceExpression conditionVar = new CodeVariableReferenceExpression(conditionVarName);
                method.Statements.Add(new CodeVariableDeclarationStatement("TriggerCondition", conditionVarName, new CodeObjectCreateExpression("TriggerCondition")));
                GenerateDataCondition(parentClass, method, conditionVar, condition.Binding, condition.Value, conditionVarName);
                method.Statements.Add(new CodeMethodInvokeExpression(triggerVar, "Conditions.Add", conditionVar));
            }

            GenerateTriggerSetters(parentClass, method, targetType, triggerVarName, trigger.Setters);
            GenerateEnterExitActions(parentClass, method, triggerVarName, trigger, targetType.Name);
            method.Statements.Add(new CodeMethodInvokeExpression(new CodeVariableReferenceExpression(parentName), "Triggers.Add", triggerVar));
        }

        // the Binding and Value of a DataTrigger or of a condition of a MultiDataTrigger; WPF keeps a Value text as a
        // string, the library converts it to the type of the bound value like WPF
        private static void GenerateDataCondition(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeVariableReferenceExpression target, BindingBase binding, object value, string baseName)
        {
            if (binding is Binding || binding is MultiBinding)
            {
                CodeExpression bindingExpr = GetValueExpression(parentClass, method, binding, baseName);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, "Binding"), bindingExpr));
            }
            else if (binding != null)
            {
                GenerateError(method, string.Format("Data trigger binding type {0} not supported.", binding.GetType().Name));
            }

            if (value != null)
            {
                CodeExpression valueExpr = GetValueExpression(parentClass, method, value, baseName);
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, "Value"), valueExpr));
            }
        }

        private static void GenerateTriggerSetters(CodeTypeDeclaration parentClass, CodeMemberMethod method, Type targetType, string triggerVarName, SetterBaseCollection setters)
        {
            int setterIndex = 0;
            foreach (var setterBase in setters)
            {
                Setter setter = setterBase as Setter;
                if (setter == null)
                {
                    string errorText = string.Format("Setter type {0} not supported.", setterBase.GetType().Name);
                    Console.WriteLine(errorText);
                    method.Statements.Add(new CodeSnippetStatement("#error " + errorText));
                    continue;
                }

                string setterVarName = triggerVarName + "_S_" + setterIndex;
                GenerateSetter(parentClass, method, targetType, setter, setterVarName);
                method.Statements.Add(new CodeMethodInvokeExpression(
                    new CodeVariableReferenceExpression(triggerVarName), "Setters.Add", new CodeVariableReferenceExpression(setterVarName)));
                setterIndex++;
            }
        }

        private static void GenerateTrigger(CodeTypeDeclaration parentClass, CodeMemberMethod method, string parentName, Type targetType, int triggerIndex, Trigger trigger)
        {
            string triggerVarName = parentName + "_T_" + triggerIndex;
            CodeVariableDeclarationStatement triggerVar =
                new CodeVariableDeclarationStatement("Trigger", triggerVarName, new CodeObjectCreateExpression("Trigger"));
            method.Statements.Add(triggerVar);

            CodeAssignStatement triggerProperty = new CodeAssignStatement(
                new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(triggerVarName), "Property"),
                new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(ConditionOwnerName(targetType, trigger.SourceName, trigger.Property)),
                    trigger.Property.Name + "Property"));
            method.Statements.Add(triggerProperty);
            GenerateSourceName(method, triggerVarName, trigger.SourceName);

            CodeExpression triggerValueExpr = GetValueExpression(parentClass, method, trigger.Value, triggerVarName);

            CodeAssignStatement triggerValue = new CodeAssignStatement(
                new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(triggerVarName), "Value"),
                triggerValueExpr);
            method.Statements.Add(triggerValue);

            int setterIndex = 0;
            foreach (var setterBase in trigger.Setters)
            {
                Setter setter = setterBase as Setter;
                if (setter != null)
                {
                    string setterVarName = triggerVarName + "_S_" + setterIndex;

                    GenerateSetter(parentClass, method, targetType, setter, setterVarName);

                    CodeMethodInvokeExpression addSetter = new CodeMethodInvokeExpression(
                        new CodeVariableReferenceExpression(triggerVarName), "Setters.Add", new CodeVariableReferenceExpression(setterVarName));
                    method.Statements.Add(addSetter);

                    setterIndex++;
                }
                else
                {
                    string errorText = string.Format("Setter type {0} not supported.", setterBase.GetType().Name);
                    Console.WriteLine(errorText);

                    CodeSnippetStatement error = new CodeSnippetStatement("#error " + errorText);
                    method.Statements.Add(error);
                }
            }

            GenerateEnterExitActions(parentClass, method, triggerVarName, trigger, targetType.Name);

            CodeMethodInvokeExpression addTrigger = new CodeMethodInvokeExpression(
                        new CodeVariableReferenceExpression(parentName), "Triggers.Add", new CodeVariableReferenceExpression(triggerVarName));
            method.Statements.Add(addTrigger);
        }

        /// <summary>
        /// Generates the setter.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="targetType">Type of the target.</param>
        /// <param name="setter">The setter.</param>
        /// <param name="setterVarName">Name of the setter variable.</param>
        public static void GenerateSetter(CodeTypeDeclaration parentClass, CodeMemberMethod method, Type targetType, Setter setter, string setterVarName)
        {
            object setterValue = setter.Value;
            if (setterValue is double)
            {
                setterValue = Convert.ToSingle(setterValue); // TODO maybe there is better solution for this
            }

            CodeExpression setterValueExpr = GetValueExpression(parentClass, method, setterValue, setterVarName);
            if (setterValueExpr != null)
            {
                // a property the target type does not have (Control.Background in a DataTemplate trigger, set on the
                // ContentPresenter) is named by its owner type: WPF describes it as attached to the target type
                if (targetType == null || !string.IsNullOrEmpty(setter.TargetName) || IsForeignProperty(setter.Property, targetType))
                {
                    targetType = LibraryOwnerType(setter.Property);
                }
                else if (setter.Property.OwnerType == typeof(ContextMenuService) && setter.Property != ContextMenuService.ContextMenuProperty)
                {
                    // an attached property of the service in a style of an element (ContextMenuService.IsEnabled): the
                    // target type has a property of its own with that name
                    targetType = typeof(ContextMenuService);
                }

                string propertyName = setter.Property.Name;
                CodeVariableDeclarationStatement setterVar =
                    new CodeVariableDeclarationStatement("Setter", setterVarName,
                        new CodeObjectCreateExpression(
                            "Setter",
                            new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(targetType.Name), propertyName + "Property"),
                            setterValueExpr
                            ));

                method.Statements.Add(setterVar);

                if (!string.IsNullOrEmpty(setter.TargetName))
                {
                    CodeAssignStatement setterTargetName = new CodeAssignStatement(
                        new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(setterVarName), "TargetName"),
                        new CodePrimitiveExpression(setter.TargetName));
                    method.Statements.Add(setterTargetName);
                }
            }
            else
            {
                string errorText = "Setter value type unknown - " + setter.Value.GetType();
                Console.WriteLine(errorText);

                CodeSnippetStatement error = new CodeSnippetStatement("#error " + errorText);
                method.Statements.Add(error);
            }
        }

        private static bool IsForeignProperty(DependencyProperty property, Type targetType)
        {
            System.ComponentModel.DependencyPropertyDescriptor descriptor = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(property, targetType);
            return descriptor == null || descriptor.IsAttached;
        }

        /// <summary>
        /// Generates the event trigger.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="typeName">Name of the type.</param>
        /// <param name="fieldReference">The field reference.</param>
        /// <param name="parentName">Name of the parent.</param>
        /// <param name="index">The index.</param>
        /// <param name="trigger">The trigger.</param>
        public static void GenerateEventTrigger(CodeTypeDeclaration parentClass, CodeMemberMethod method, string typeName, CodeExpression fieldReference, string parentName, int index, System.Windows.EventTrigger trigger)
        {
            string triggerVarName = parentName + "_ET_" + index;
            var routedEvent = new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeName), trigger.RoutedEvent.Name + "Event");

            if (fieldReference != null)
            {
                var triggerVar = new CodeVariableDeclarationStatement("EventTrigger", triggerVarName, new CodeObjectCreateExpression("EventTrigger", routedEvent, fieldReference));
                method.Statements.Add(triggerVar);
            }
            else
            {
                var triggerVar = new CodeVariableDeclarationStatement("EventTrigger", triggerVarName, new CodeObjectCreateExpression("EventTrigger", routedEvent));
                method.Statements.Add(triggerVar);
            }

            var triggerVarRef = new CodeVariableReferenceExpression(triggerVarName);
            var addTrigger = new CodeMethodInvokeExpression(new CodeVariableReferenceExpression(parentName), "Triggers.Add", triggerVarRef);
            method.Statements.Add(addTrigger);

            GenerateActions(parentClass, method, trigger.Actions, triggerVarName + "_AC_", new CodeMethodReferenceExpression(triggerVarRef, "AddAction"), typeName);

            GenerateAttachedProperties(method, triggerVarRef, trigger, typeName);
            // named after the trigger, each trigger of the method gets its own binding variables
            GenerateBindings(method, triggerVarRef, trigger, triggerVarName);
        }

        /// <summary>
        /// Generates the enter and exit actions of a property trigger (Trigger, MultiTrigger).
        /// </summary>
        private static void GenerateEnterExitActions(CodeTypeDeclaration parentClass, CodeMemberMethod method, string triggerVarName, System.Windows.TriggerBase trigger, string typeName)
        {
            var triggerVarRef = new CodeVariableReferenceExpression(triggerVarName);
            GenerateActions(parentClass, method, trigger.EnterActions, triggerVarName + "_EN_", new CodeMethodReferenceExpression(triggerVarRef, "EnterActions.Add"), typeName);
            GenerateActions(parentClass, method, trigger.ExitActions, triggerVarName + "_EX_", new CodeMethodReferenceExpression(triggerVarRef, "ExitActions.Add"), typeName);
        }

        /// <summary>
        /// Generates the actions, each one is added by the add method: BeginStoryboard, and StopStoryboard,
        /// RemoveStoryboard, PauseStoryboard and ResumeStoryboard with the name of a BeginStoryboard of the same triggers.
        /// Any other action, or a name of no BeginStoryboard there, is an #error: code that behaves differently is worse
        /// than code that does not build.
        /// </summary>
        private static void GenerateActions(CodeTypeDeclaration parentClass, CodeMemberMethod method, IList<System.Windows.TriggerAction> actions, string namePrefix, CodeMethodReferenceExpression addMethod, string typeName)
        {
            for (int j = 0; j < actions.Count; j++)
            {
                ControllableStoryboardAction controllable = actions[j] as ControllableStoryboardAction;
                if (controllable is StopStoryboard || controllable is RemoveStoryboard || controllable is PauseStoryboard ||
                    controllable is ResumeStoryboard)
                {
                    GenerateControllableAction(method, controllable, namePrefix + j, addMethod);
                    continue;
                }

                BeginStoryboard beginStoryboard = actions[j] as BeginStoryboard;
                if (beginStoryboard == null)
                {
                    method.Statements.Add(new CodeSnippetStatement("#error Trigger action type " + actions[j].GetType().Name + " is not supported"));
                    continue;
                }

                string actionName = beginStoryboard.Name;
                if (string.IsNullOrEmpty(actionName))
                {
                    actionName = namePrefix + j;
                }

                var beginStoryboardVar = new CodeVariableDeclarationStatement("BeginStoryboard", actionName, new CodeObjectCreateExpression("BeginStoryboard"));
                method.Statements.Add(beginStoryboardVar);

                var nameAssign = new CodeAssignStatement(
                    new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(actionName), "Name"),
                    new CodePrimitiveExpression(actionName));
                method.Statements.Add(nameAssign);

                method.Statements.Add(new CodeMethodInvokeExpression(addMethod, new CodeVariableReferenceExpression(actionName)));

                if (beginStoryboard.Storyboard != null)
                {
                    GenerateStoryboard(parentClass, method, beginStoryboard.Storyboard, actionName, typeName);
                }
            }
        }

        private static void GenerateControllableAction(CodeMemberMethod method, ControllableStoryboardAction action, string actionName, CodeMethodReferenceExpression addMethod)
        {
            string name = action.BeginStoryboardName;
            if (beginStoryboardNames == null || string.IsNullOrEmpty(name) || !beginStoryboardNames.Contains(name))
            {
                method.Statements.Add(new CodeSnippetStatement("#error " + action.GetType().Name + " BeginStoryboardName '" + name +
                    "' names no BeginStoryboard of the same triggers"));
                return;
            }

            string typeName = action.GetType().Name;
            method.Statements.Add(new CodeVariableDeclarationStatement(typeName, actionName, new CodeObjectCreateExpression(typeName)));
            var actionRef = new CodeVariableReferenceExpression(actionName);
            method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(actionRef, "BeginStoryboardName"), new CodePrimitiveExpression(name)));
            method.Statements.Add(new CodeMethodInvokeExpression(addMethod, actionRef));
        }

        private static void GenerateStoryboard(CodeTypeDeclaration classType, CodeMemberMethod method, Storyboard storyboard, string actionName, string typeName)
        {
            string storyboardName = storyboard.Name;
            if (string.IsNullOrEmpty(storyboardName))
            {
                storyboardName = actionName + "_SB";
            }

            CodeExpression storyboardRef = GenerateStoryboardValue(classType, method, storyboard, storyboardName, typeName);

            var storyboardAssign = new CodeAssignStatement(
                new CodeFieldReferenceExpression(new CodeVariableReferenceExpression(actionName), "Storyboard"), storyboardRef);
            method.Statements.Add(storyboardAssign);
        }

        /// <summary>
        /// Generates a storyboard with its timelines in a variable and returns the variable.
        /// </summary>
        /// <param name="classType">The generated class.</param>
        /// <param name="method">The method.</param>
        /// <param name="storyboard">The storyboard.</param>
        /// <param name="storyboardName">Name of the storyboard variable.</param>
        /// <param name="typeName">The type whose properties the timelines animate (a TargetProperty without owner), null
        /// for a storyboard without a target type (a resource): the owner is found from the property name.</param>
        /// <returns>The storyboard variable.</returns>
        public static CodeExpression GenerateStoryboardValue(CodeTypeDeclaration classType, CodeMemberMethod method, Storyboard storyboard, string storyboardName, string typeName)
        {
            var storyboardVar = new CodeVariableDeclarationStatement("Storyboard", storyboardName, new CodeObjectCreateExpression("Storyboard"));
            method.Statements.Add(storyboardVar);

            var storyboardRef = new CodeVariableReferenceExpression(storyboardName);
            var nameAssign = new CodeAssignStatement(new CodeFieldReferenceExpression(storyboardRef, "Name"), new CodePrimitiveExpression(storyboardName));
            method.Statements.Add(nameAssign);
            Values.TimelineGeneratorValue.GenerateTiming(method, storyboardRef, storyboard);

            for (int i = 0; i < storyboard.Children.Count; i++)
            {
                var timeline = storyboard.Children[i];
                if (!(timeline is AnimationTimeline))
                {
                    method.Statements.Add(new CodeSnippetStatement("#error A " + timeline.GetType().Name + " in a Storyboard is not supported"));
                    continue;
                }

                string timelineName = timeline.Name;
                if (string.IsNullOrEmpty(timelineName))
                {
                    timelineName = storyboardName + "_TL_" + i;
                }

                CodeExpression timelineValueExpr = CodeComHelper.GetValueExpression(classType, method, timeline, timelineName);

                CodeComHelper.GenerateAttachedProperties(method, timelineValueExpr, timeline,
                    NamedTargetTypeName(timeline) ?? typeName ?? TargetPropertyOwnerName(timeline));

                var addTimeline = new CodeMethodInvokeExpression(storyboardRef, "Children.Add", timelineValueExpr);
                method.Statements.Add(addTimeline);
            }

            return storyboardRef;
        }

        /// <summary>
        /// The element whose triggers are being generated: a Storyboard.TargetName of their animations names an element
        /// of its name scope. Null outside the triggers of an element.
        /// </summary>
        public static FrameworkElement StoryboardTargetScope { get; set; }

        // the type of the element a Storyboard.TargetName names: a TargetProperty without owner ("Text") is a property of
        // it, not of the element with the trigger (WPF); null without a target name or when the name is not found
        private static string NamedTargetTypeName(Timeline timeline)
        {
            string targetName = Storyboard.GetTargetName(timeline);
            if (string.IsNullOrEmpty(targetName) || StoryboardTargetScope == null)
            {
                return null;
            }

            object target = StoryboardTargetScope.FindName(targetName);
            return target != null ? TypeReferenceName(target.GetType()) : null;
        }

        // the type that declares the property of a TargetProperty without owner ("Opacity") of a storyboard that has no
        // target type, the property of an element or control (UIElement, FrameworkElement, Control)
        private static string TargetPropertyOwnerName(Timeline timeline)
        {
            PropertyPath path = Storyboard.GetTargetProperty(timeline);
            if (path != null && path.PathParameters.Count == 0)
            {
                FieldInfo field = typeof(Control).GetField(path.Path + "Property", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
                if (field != null)
                {
                    return field.DeclaringType.Name;
                }
            }

            return "UIElement";
        }

        /// <summary>
        /// Generates the easing function.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="parentAnimation">The parent animation.</param>
        /// <param name="baseName">Name of the base.</param>
        /// <param name="easingFunc">The easing function.</param>
        public static void GenerateEasingFunction(CodeMemberMethod method, CodeExpression parentAnimation, string baseName, EasingFunctionBase easingFunc)
        {
            string easingName = baseName + "_EA";
            string easingType = easingFunc.GetType().Name;
            var easingVar = new CodeVariableDeclarationStatement(easingType, easingName, new CodeObjectCreateExpression(easingType));
            method.Statements.Add(easingVar);

            var easingVarRef = new CodeVariableReferenceExpression(easingName);
            var easingAssign = new CodeAssignStatement(new CodeFieldReferenceExpression(parentAnimation, "EasingFunction"), easingVarRef);
            method.Statements.Add(easingAssign);

            CodeComHelper.GenerateEnumField<EasingMode>(method, easingVarRef, easingFunc, EasingFunctionBase.EasingModeProperty);

            BackEase backEase = easingFunc as BackEase;
            if (backEase != null)
            {
                CodeComHelper.GenerateFieldDoubleToFloat(method, easingVarRef, backEase, BackEase.AmplitudeProperty);
                return;
            }

            BounceEase bounce = easingFunc as BounceEase;
            if (bounce != null)
            {
                CodeComHelper.GenerateField<int>(method, easingVarRef, bounce, BounceEase.BouncesProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, easingVarRef, bounce, BounceEase.BouncinessProperty);
                return;
            }

            ElasticEase elastic = easingFunc as ElasticEase;
            if (elastic != null)
            {
                CodeComHelper.GenerateField<int>(method, easingVarRef, elastic, ElasticEase.OscillationsProperty);
                CodeComHelper.GenerateFieldDoubleToFloat(method, easingVarRef, elastic, ElasticEase.SpringinessProperty);
                return;
            }

            ExponentialEase expo = easingFunc as ExponentialEase;
            if (expo != null)
            {
                CodeComHelper.GenerateFieldDoubleToFloat(method, easingVarRef, expo, ExponentialEase.ExponentProperty);
                return;
            }

            PowerEase power = easingFunc as PowerEase;
            if (power != null)
            {
                CodeComHelper.GenerateFieldDoubleToFloat(method, easingVarRef, power, PowerEase.PowerProperty);
            }
        }

        /// <summary>
        /// Generates the color field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateColorField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                Color value = (Color)source.GetValue(property);
                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(target, property.Name),
                    new CodeObjectCreateExpression("ColorW",
                        new CodePrimitiveExpression(value.R),
                        new CodePrimitiveExpression(value.G),
                        new CodePrimitiveExpression(value.B),
                        new CodePrimitiveExpression(value.A))
                    ));
            }
        }

        /// <summary>
        /// Generates the rectangle field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GenerateRectangleField(CodeMemberMethod method, CodeExpression target, RectangleGeometry source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                Rect value = (Rect)source.GetValue(property);
                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(target, property.Name),
                    new CodeObjectCreateExpression("Rect",
                        new CodePrimitiveExpression(value.X),
                        new CodePrimitiveExpression(value.Y),
                        new CodePrimitiveExpression(value.Width),
                        new CodePrimitiveExpression(value.Height))
                    ));
            }
        }

        /// <summary>
        /// Generates the point field.
        /// </summary>
        /// <param name="method">The method.</param>
        /// <param name="target">The target.</param>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        public static void GeneratePointField(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                Point value = (Point)source.GetValue(property);
                method.Statements.Add(new CodeAssignStatement(
                    new CodeFieldReferenceExpression(target, property.Name),
                    new CodeObjectCreateExpression("PointF",
                        new CodePrimitiveExpression(value.X),
                        new CodePrimitiveExpression(value.Y))
                    ));
            }
        }

        /// <summary>
        /// Determines whether [is default value] [the specified source].
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="property">The property.</param>
        /// <returns></returns>
        public static bool IsDefaultValue(DependencyObject source, DependencyProperty property)
        {
            object value = source.GetValue(property);
            return value == DependencyProperty.UnsetValue || (value != null && value.Equals(property.DefaultMetadata.DefaultValue));
        }
    }
}
