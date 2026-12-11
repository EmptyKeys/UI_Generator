using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using EmptyKeys.UserInterface.Designer;
using TextBlock = System.Windows.Controls.TextBlock;

namespace EmptyKeys.UserInterface.Generator.Types
{
    /// <summary>
    /// Implements Text Block control generator
    /// </summary>
    public class TextBlockGeneratorType : ElementGeneratorType
    {
        // the inline types are written with their namespace, the generated files do not import it
        private const string DocumentsNamespace = "EmptyKeys.UserInterface.Documents.";

        /// <summary>
        /// Gets the type of the xaml.
        /// </summary>
        /// <value>
        /// The type of the xaml.
        /// </value>
        public override Type XamlType
        {
            get { return typeof(TextBlock); }
        }


        /// <summary>
        /// Generates code
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="classType">Type of the class.</param>
        /// <param name="method">The initialize method.</param>
        /// <param name="generateField">if set to <c>true</c> [generate field].</param>
        /// <returns></returns>
        public override CodeExpression Generate(DependencyObject source, CodeTypeDeclaration classType, CodeMemberMethod method, bool generateField)
        {
            CodeExpression fieldReference = base.Generate(source, classType, method, generateField);

            TextBlock textBlock = source as TextBlock;
            CodeComHelper.GenerateBrushField(method, fieldReference, source, TextBlock.BackgroundProperty);
            CodeComHelper.GenerateBrushField(method, fieldReference, source, TextBlock.ForegroundProperty);

            // the generator decides itself whether the content is plain, never from WPF's Text: it is "" for
            // <Bold>only bold</Bold> and the first run for Click <Hyperlink>here</Hyperlink> now
            if (BindingOperations.IsDataBound(source, TextBlock.TextProperty))
            {
                // the binding is generated with the other bindings
            }
            else if (textBlock.Inlines.Count == 0)
            {
                CodeComHelper.GenerateField<string>(method, fieldReference, source, TextBlock.TextProperty);
            }
            else if (IsPlainRun(textBlock.Inlines))
            {
                string runText = ((Run)textBlock.Inlines.FirstInline).Text;
                object localText = source.ReadLocalValue(TextBlock.TextProperty);
                if (localText == DependencyProperty.UnsetValue &&
                    DependencyPropertyHelper.GetValueSource(textBlock, TextBlock.TextProperty).BaseValueSource <= BaseValueSource.Default)
                {
                    // the run is the content (<TextBlock>text</TextBlock> or <Run>): it is emitted as Text; a Text from
                    // a style or a template stays with the style
                    CodeComHelper.GenerateFieldNonGeneric(method, fieldReference, "Text", runText);
                }
                else if (CodeComHelper.IsValidForFieldGenerator(localText))
                {
                    // Text="...": the output is the same as without inlines
                    CodeComHelper.GenerateField<string>(method, fieldReference, source, TextBlock.TextProperty);
                }

                // a resource reference or another expression on Text is emitted with the other references, the
                // resolved run text must not overwrite it
            }
            else
            {
                GenerateInlines(classType, method, new CodeFieldReferenceExpression(fieldReference, "Inlines"), textBlock.Inlines, textBlock.Name, generateField);
                AddInlineFonts(textBlock, textBlock.Inlines, method);
            }

            CodeComHelper.GenerateThicknessField(method, fieldReference, source, TextBlock.PaddingProperty);
            CodeComHelper.GenerateEnumField<TextAlignment>(method, fieldReference, source, TextBlock.TextAlignmentProperty);
            CodeComHelper.GenerateEnumField<TextWrapping>(method, fieldReference, source, TextBlock.TextWrappingProperty);
            CodeComHelper.GenerateEnumField<TextTrimming>(method, fieldReference, source, TextBlock.TextTrimmingProperty);
            GenerateTextDecorations(method, fieldReference, source, TextBlock.TextDecorationsProperty);

            if (!CodeComHelper.IsDefaultValue(source, TextBlock.FontFamilyProperty) ||
                !CodeComHelper.IsDefaultValue(source, TextBlock.FontSizeProperty) ||
                !CodeComHelper.IsDefaultValue(source, TextBlock.FontStyleProperty) ||
                !CodeComHelper.IsDefaultValue(source, TextBlock.FontWeightProperty))
            {
                FontGenerator.Instance.AddFont(textBlock.FontFamily, textBlock.FontSize, textBlock.FontStyle, textBlock.FontWeight, method);
            }

            AddMarkupFonts(textBlock, method);

            CodeComHelper.GenerateFontFamilyField(method, fieldReference, source, TextBlock.FontFamilyProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(method, fieldReference, source, TextBlock.FontSizeProperty);
            CodeComHelper.GenerateFontStyleField(method, fieldReference, source, TextBlock.FontStyleProperty, TextBlock.FontWeightProperty);
            CodeComHelper.GenerateFontWeightField(method, fieldReference, source, TextBlock.FontWeightProperty);

            return fieldReference;
        }

        /// <summary>
        /// Content of one run with only its text: the block gets it as Text, the output is the same as for a Text.
        /// </summary>
        private static bool IsPlainRun(InlineCollection inlines)
        {
            if (inlines.Count != 1)
            {
                return false;
            }

            Run run = inlines.FirstInline as Run;
            if (run == null || run.GetType() != typeof(Run))
            {
                return false;
            }

            LocalValueEnumerator values = run.GetLocalValueEnumerator();
            while (values.MoveNext())
            {
                if (values.Current.Property != Run.TextProperty || BindingOperations.IsDataBound(run, Run.TextProperty))
                {
                    return false;
                }
            }

            return true;
        }

        private static CodeTypeReference DocumentsType(string name)
        {
            return new CodeTypeReference(DocumentsNamespace + name);
        }

        /// <summary>
        /// Generates the inlines and adds them to the collection.
        /// </summary>
        private static void GenerateInlines(CodeTypeDeclaration classType, CodeMemberMethod method, CodeExpression collection, InlineCollection inlines, string baseName, bool generateField)
        {
            int index = 0;
            foreach (Inline inline in inlines)
            {
                string name = baseName + "_i" + index;
                index++;
                CodeExpression inlineReference = GenerateInline(classType, method, inline, name, generateField);
                if (inlineReference != null)
                {
                    method.Statements.Add(new CodeMethodInvokeExpression(collection, "Add", inlineReference));
                }
            }
        }

        private static CodeExpression GenerateInline(CodeTypeDeclaration classType, CodeMemberMethod method, Inline inline, string name, bool generateField)
        {
            string typeName = inline.GetType().Name;
            switch (typeName)
            {
                case "Run":
                case "Span":
                case "Bold":
                case "Italic":
                case "Underline":
                case "Hyperlink":
                case "LineBreak":
                case "InlineUIContainer":
                    break;
                default:
                    CodeComHelper.GenerateError(method, string.Format("Inline {0} is not supported", typeName));
                    return null;
            }

            method.Statements.Add(new CodeVariableDeclarationStatement(DocumentsType(typeName), name, new CodeObjectCreateExpression(DocumentsType(typeName))));
            CodeVariableReferenceExpression reference = new CodeVariableReferenceExpression(name);

            Run run = inline as Run;
            if (run != null)
            {
                CodeComHelper.GenerateField<string>(method, reference, run, Run.TextProperty);
            }

            GenerateInlineBrush(method, reference, inline, TextElement.ForegroundProperty, name);
            GenerateInlineBrush(method, reference, inline, TextElement.BackgroundProperty, name);
            CodeComHelper.GenerateFontFamilyField(method, reference, inline, TextElement.FontFamilyProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(method, reference, inline, TextElement.FontSizeProperty);
            if (CodeComHelper.IsValidForFieldGenerator(inline.ReadLocalValue(TextElement.FontStyleProperty)))
            {
                string style = inline.FontStyle == FontStyles.Normal ? "Regular" : "Italic";
                CodeComHelper.GenerateEnumField(method, reference, "FontStyle", "FontStyle", style);
            }

            CodeComHelper.GenerateFontWeightField(method, reference, inline, TextElement.FontWeightProperty);
            GenerateTextDecorations(method, reference, inline, Inline.TextDecorationsProperty);
            if (CodeComHelper.IsValidForFieldGenerator(inline.ReadLocalValue(Inline.BaselineAlignmentProperty)))
            {
                CodeComHelper.GenerateEnumField(method, reference, "BaselineAlignment", DocumentsNamespace + "BaselineAlignment", inline.BaselineAlignment.ToString());
            }

            Hyperlink link = inline as Hyperlink;
            if (link != null)
            {
                if (CodeComHelper.IsValidForFieldGenerator(link.ReadLocalValue(Hyperlink.NavigateUriProperty)) && link.NavigateUri != null)
                {
                    method.Statements.Add(new CodeAssignStatement(
                        new CodeFieldReferenceExpression(reference, "NavigateUri"),
                        new CodeObjectCreateExpression("Uri", new CodePrimitiveExpression(link.NavigateUri.OriginalString),
                            new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("UriKind"), "RelativeOrAbsolute"))));
                }

                CodeComHelper.GenerateField<string>(method, reference, link, Hyperlink.TargetNameProperty);
                CodeComHelper.GenerateField<bool>(method, reference, link, ContentElement.IsEnabledProperty);
                object parameter = link.ReadLocalValue(Hyperlink.CommandParameterProperty);
                if (CodeComHelper.IsValidForFieldGenerator(parameter) && (parameter == null || parameter is string || parameter.GetType().IsPrimitive))
                {
                    CodeComHelper.GenerateFieldNonGeneric(method, reference, "CommandParameter", parameter);
                }
            }

            CodeComHelper.GenerateBindings(method, reference, inline, name);
            CodeComHelper.GenerateResourceReferences(method, reference, inline);

            Span span = inline as Span;
            if (span != null)
            {
                GenerateInlines(classType, method, new CodeFieldReferenceExpression(reference, "Inlines"), span.Inlines, name, generateField);
            }

            InlineUIContainer container = inline as InlineUIContainer;
            if (container != null && container.Child != null)
            {
                TypeGenerator generator = new TypeGenerator();
                CodeExpression child = generator.ProcessGenerators(container.Child, classType, method, generateField);
                if (child != null)
                {
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(reference, "Child"), child));
                }
            }

            return reference;
        }

        private static void GenerateInlineBrush(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property, string name)
        {
            if (!CodeComHelper.IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                return;
            }

            Brush brush = source.GetValue(property) as Brush;
            if (brush == null)
            {
                return;
            }

            CodeExpression brushExpr = CodeComHelper.GenerateBrushInstance(method, brush, name + "_" + property.Name);
            if (brushExpr != null)
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), brushExpr));
                if (brush.Opacity != (double)Brush.OpacityProperty.DefaultMetadata.DefaultValue)
                {
                    CodeComHelper.GenerateFieldNonGeneric(method, target, property.Name + ".Opacity", (float)brush.Opacity);
                }
            }
        }

        /// <summary>
        /// The decorations of WPF (a collection of pens) as the flags of the library, by the location of each.
        /// </summary>
        private static void GenerateTextDecorations(CodeMemberMethod method, CodeExpression target, DependencyObject source, DependencyProperty property)
        {
            if (!CodeComHelper.IsValidForFieldGenerator(source.ReadLocalValue(property)))
            {
                return;
            }

            TextDecorationCollection decorations = source.GetValue(property) as TextDecorationCollection;
            List<string> names = new List<string>();
            if (decorations != null)
            {
                foreach (TextDecoration decoration in decorations)
                {
                    string location = decoration.Location == TextDecorationLocation.OverLine ? "OverLine" : decoration.Location.ToString();
                    if (!names.Contains(location))
                    {
                        names.Add(location);
                    }
                }
            }

            CodeTypeReferenceExpression type = new CodeTypeReferenceExpression(DocumentsNamespace + "TextDecorations");
            CodeExpression value = new CodeFieldReferenceExpression(type, names.Count > 0 ? names[0] : "None");
            for (int i = 1; i < names.Count; i++)
            {
                value = new CodeBinaryOperatorExpression(value, CodeBinaryOperatorType.BitwiseOr, new CodeFieldReferenceExpression(type, names[i]));
            }

            method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, property.Name), value));
        }

        /// <summary>
        /// Registers the fonts of the runs that use another font than the block (the inherited values of the loaded
        /// WPF objects), so a bold run gets its bold font.
        /// </summary>
        private static void AddInlineFonts(TextBlock textBlock, InlineCollection inlines, CodeMemberMethod method)
        {
            foreach (Inline inline in inlines)
            {
                Span span = inline as Span;
                if (span != null)
                {
                    AddInlineFonts(textBlock, span.Inlines, method);
                    continue;
                }

                if (inline is Run && !SameFont(inline.FontFamily, inline.FontSize, inline.FontStyle, inline.FontWeight, textBlock))
                {
                    FontGenerator.Instance.AddFont(inline.FontFamily, inline.FontSize, inline.FontStyle, inline.FontWeight, method);
                }
            }
        }

        private static bool SameFont(FontFamily family, double size, FontStyle style, FontWeight weight, TextBlock textBlock)
        {
            return family.Source == textBlock.FontFamily.Source && size == textBlock.FontSize &&
                (style == FontStyles.Normal) == (textBlock.FontStyle == FontStyles.Normal) &&
                (weight.ToOpenTypeWeight() >= 600) == (textBlock.FontWeight.ToOpenTypeWeight() >= 600);
        }

        /// <summary>
        /// Registers the fonts the markup tags of a literal Text use ([b], [i], [size], [font]). For a bound Text the
        /// project can ask for the bold, italic and bold italic variants of the block's font.
        /// </summary>
        private static void AddMarkupFonts(TextBlock textBlock, CodeMemberMethod method)
        {
            if (BindingOperations.IsDataBound(textBlock, TextBlock.TextProperty))
            {
                if (FontGenerator.Instance.MarkupFontVariants)
                {
                    FontGenerator.Instance.AddFont(textBlock.FontFamily, textBlock.FontSize, textBlock.FontStyle, FontWeights.Bold, method);
                    FontGenerator.Instance.AddFont(textBlock.FontFamily, textBlock.FontSize, FontStyles.Italic, textBlock.FontWeight, method);
                    FontGenerator.Instance.AddFont(textBlock.FontFamily, textBlock.FontSize, FontStyles.Italic, FontWeights.Bold, method);
                }

                return;
            }

            if (!CodeComHelper.IsValidForFieldGenerator(textBlock.ReadLocalValue(TextBlock.TextProperty)))
            {
                return;
            }

            string text = textBlock.Text;
            if (string.IsNullOrEmpty(text) || text.IndexOf('[') < 0)
            {
                return;
            }

            MarkupFontCollector collector = new MarkupFontCollector(textBlock, method);
            EmptyKeys.UserInterface.Documents.BBCodeParser.Parse(text, collector);
        }

        /// <summary>
        /// Registers the font of every text of the markup that is not in the font of the block.
        /// </summary>
        private sealed class MarkupFontCollector : EmptyKeys.UserInterface.Documents.IBBCodeBuilder
        {
            private readonly TextBlock textBlock;
            private readonly CodeMemberMethod method;
            private readonly List<EmptyKeys.UserInterface.Documents.BBCodeTag> open = new List<EmptyKeys.UserInterface.Documents.BBCodeTag>();

            internal MarkupFontCollector(TextBlock textBlock, CodeMemberMethod method)
            {
                this.textBlock = textBlock;
                this.method = method;
            }

            public bool TryGetNamedColor(string name, out uint argb)
            {
                argb = 0;
                return typeof(Colors).GetProperty(name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.IgnoreCase) != null;
            }

            public void AddText(string text)
            {
                FontFamily family = textBlock.FontFamily;
                double size = textBlock.FontSize;
                FontStyle style = textBlock.FontStyle;
                FontWeight weight = textBlock.FontWeight;
                foreach (EmptyKeys.UserInterface.Documents.BBCodeTag tag in open)
                {
                    switch (tag.Kind)
                    {
                        case EmptyKeys.UserInterface.Documents.BBCodeTagKind.Bold:
                            weight = FontWeights.Bold;
                            break;
                        case EmptyKeys.UserInterface.Documents.BBCodeTagKind.Italic:
                            style = FontStyles.Italic;
                            break;
                        case EmptyKeys.UserInterface.Documents.BBCodeTagKind.Size:
                            size = tag.Size;
                            break;
                        case EmptyKeys.UserInterface.Documents.BBCodeTagKind.Font:
                            family = new FontFamily(tag.Font);
                            break;
                    }
                }

                if (!SameFont(family, size, style, weight, textBlock))
                {
                    FontGenerator.Instance.AddFont(family, size, style, weight, method);
                }
            }

            public void Open(EmptyKeys.UserInterface.Documents.BBCodeTag tag)
            {
                open.Add(tag);
            }

            public void Close()
            {
                if (open.Count > 0)
                {
                    open.RemoveAt(open.Count - 1);
                }
            }
        }
    }
}
