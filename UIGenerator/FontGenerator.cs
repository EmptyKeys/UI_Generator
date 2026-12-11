using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Xml.Linq;

namespace EmptyKeys.UserInterface.Generator
{
    /// <summary>
    /// Implements Font and Font asset generator
    /// </summary>
    public sealed class FontGenerator
    {
        private static FontGenerator singleton = new FontGenerator();

        /// <summary>
        /// Gets the instance.
        /// </summary>
        /// <value>
        /// The instance.
        /// </value>
        public static FontGenerator Instance
        {
            get
            {
                return singleton;
            }
        }

        private Dictionary<int, FontInfo> fonts = new Dictionary<int, FontInfo>();
        private Dictionary<int, FontInfo> generateFonts = new Dictionary<int, FontInfo>();

        /// <summary>
        /// Prevents a default instance of the <see cref="FontGenerator"/> class from being created.
        /// </summary>
        private FontGenerator()
        {
        }

        /// <summary>
        /// Gets or sets a value indicating whether a text block with a bound Text gets the bold, italic and bold
        /// italic variants of its font, for markup tags in the text (the generator cannot see a bound text).
        /// </summary>
        /// <value>
        ///   <c>true</c> to register the variants; otherwise, <c>false</c>.
        /// </value>
        public bool MarkupFontVariants { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the generated code registers the fonts it uses with the font
        /// manager (FontManager.Instance.AddFont with the names of the generated font assets). An app that registers
        /// its own fonts turns it off: a registration of the generated code would replace its asset of the font.
        /// </summary>
        /// <value>
        ///   <c>true</c> to register the fonts (the default); otherwise, <c>false</c>.
        /// </value>
        public bool RegisterFonts { get; set; } = true;

        /// <summary>
        /// Adds the font.
        /// </summary>
        /// <param name="family">The family.</param>
        /// <param name="size">The size.</param>
        /// <param name="style">The style.</param>
        /// <param name="weight">The weight.</param>
        /// <param name="method">The method.</param>
        public void AddFont(FontFamily family, double size, FontStyle style, FontWeight weight, CodeMemberMethod method)
        {
            FontInfo info = new FontInfo(family, size, style, weight);
            fonts[info.GetHashCode()] = info;
            generateFonts[info.GetHashCode()] = info;
        }

        /// <summary>
        /// Registers the fonts a style gives its target: the font of its setters (with the setters of the styles it
        /// is based on) and the font of the setters of each of its triggers. The values the style does not set come
        /// from the element the style is applied to, or from the defaults of the font properties for a style in a
        /// resource dictionary (the values an element without a font of its own has).
        /// </summary>
        /// <param name="style">The style.</param>
        /// <param name="element">The element the style is applied to, null for a style in a resource dictionary.</param>
        public void AddStyleFonts(Style style, DependencyObject element)
        {
            if (style == null)
            {
                return;
            }

            StyleFont font = new StyleFont();
            font.Family = (FontFamily)BaseValue(element, TextElement.FontFamilyProperty);
            font.Size = (double)BaseValue(element, TextElement.FontSizeProperty);
            font.Style = (FontStyle)BaseValue(element, TextElement.FontStyleProperty);
            font.Weight = (FontWeight)BaseValue(element, TextElement.FontWeightProperty);

            List<TriggerBase> triggers = new List<TriggerBase>();
            ApplyStyle(style, ref font, triggers);
            if (font.IsSet)
            {
                AddFont(font.Family, font.Size, font.Style, font.Weight, null);
            }

            foreach (TriggerBase trigger in triggers)
            {
                StyleFont triggerFont = font;
                triggerFont.IsSet = false;
                ApplySetters(TriggerSetters(trigger), ref triggerFont);
                if (triggerFont.IsSet)
                {
                    AddFont(triggerFont.Family, triggerFont.Size, triggerFont.Style, triggerFont.Weight, null);
                }
            }
        }

        private static object BaseValue(DependencyObject element, DependencyProperty property)
        {
            return element != null ? element.GetValue(property) : property.DefaultMetadata.DefaultValue;
        }

        private static void ApplyStyle(Style style, ref StyleFont font, List<TriggerBase> triggers)
        {
            if (style.BasedOn != null)
            {
                ApplyStyle(style.BasedOn, ref font, triggers);
            }

            ApplySetters(style.Setters, ref font);
            foreach (TriggerBase trigger in style.Triggers)
            {
                triggers.Add(trigger);
            }
        }

        private static void ApplySetters(SetterBaseCollection setters, ref StyleFont font)
        {
            if (setters == null)
            {
                return;
            }

            foreach (SetterBase setterBase in setters)
            {
                Setter setter = setterBase as Setter;
                if (setter == null || !string.IsNullOrEmpty(setter.TargetName))
                {
                    continue;
                }

                // a resource reference or a binding has no value here
                if (setter.Property == TextElement.FontFamilyProperty && setter.Value is FontFamily)
                {
                    font.Family = (FontFamily)setter.Value;
                    font.IsSet = true;
                }
                else if (setter.Property == TextElement.FontSizeProperty && setter.Value is double)
                {
                    font.Size = (double)setter.Value;
                    font.IsSet = true;
                }
                else if (setter.Property == TextElement.FontStyleProperty && setter.Value is FontStyle)
                {
                    font.Style = (FontStyle)setter.Value;
                    font.IsSet = true;
                }
                else if (setter.Property == TextElement.FontWeightProperty && setter.Value is FontWeight)
                {
                    font.Weight = (FontWeight)setter.Value;
                    font.IsSet = true;
                }
            }
        }

        private static SetterBaseCollection TriggerSetters(TriggerBase trigger)
        {
            Trigger propertyTrigger = trigger as Trigger;
            if (propertyTrigger != null)
            {
                return propertyTrigger.Setters;
            }

            MultiTrigger multiTrigger = trigger as MultiTrigger;
            if (multiTrigger != null)
            {
                return multiTrigger.Setters;
            }

            DataTrigger dataTrigger = trigger as DataTrigger;
            if (dataTrigger != null)
            {
                return dataTrigger.Setters;
            }

            MultiDataTrigger multiDataTrigger = trigger as MultiDataTrigger;
            return multiDataTrigger != null ? multiDataTrigger.Setters : null;
        }

        /// <summary>
        /// The font a style gives its target, and whether the style sets any of its values.
        /// </summary>
        private struct StyleFont
        {
            public FontFamily Family;
            public double Size;
            public FontStyle Style;
            public FontWeight Weight;
            public bool IsSet;
        }

        /// <summary>
        /// Generates the manager code.
        /// </summary>
        /// <param name="method">The method.</param>
        public void GenerateManagerCode(CodeMemberMethod method)
        {
            if (!RegisterFonts)
            {
                fonts.Clear();
                return;
            }

            foreach (var info in fonts.Values)
            {
                string fontName = GetFontName(info);
                float fontSize = GetFontSize(info);
                string fontStyle = GetFontStyle(info);
                string assetName = GetFontAssetName(fontName, fontSize, fontStyle);

                CodeExpression styleExpr = CodeComHelper.GenerateFontStyleExpression(info.FontStyle, info.FontWeight);

                method.Statements.Add(new CodeMethodInvokeExpression(
                    new CodeTypeReferenceExpression("FontManager"), "Instance.AddFont",
                        new CodePrimitiveExpression(fontName), new CodePrimitiveExpression((float)info.FontSize), styleExpr, new CodePrimitiveExpression(assetName)));
            }

            fonts.Clear();
        }

        /// <summary>
        /// Generates the font assets.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <param name="renderMode">The render mode.</param>
        public void GenerateFontAssets(string path, RenderMode renderMode)
        {
            if (generateFonts.Count == 0)
            {
                return;
            }

            Console.WriteLine("Generating Fonts...");
            string templatePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "SpriteFontTemplate.xml");
            string template = File.OpenText(templatePath).ReadToEnd();
            foreach (var info in generateFonts.Values)
            {
                string fontName = GetFontName(info);
                float fontSize = GetFontSize(info);
                string fontStyle = GetFontStyle(info);

                string assetName = GetFontAssetName(fontName, fontSize, fontStyle);                

                string extension = ".spritefont";
                string fileContent = string.Format(template, fontName, fontSize.ToString(CultureInfo.InvariantCulture), fontStyle);

                string fullPath = Path.Combine(path, assetName) + extension;

                if (File.Exists(fullPath))
                {
                    Console.WriteLine(string.Format("Font {0} , size {1}, style {2} file already exists on {3}", fontName, fontSize, fontStyle, fullPath));
                    continue;
                }

                using (StreamWriter outfile = new StreamWriter(fullPath, false, Encoding.UTF8))
                {
                    outfile.Write(fileContent);
                }

                Console.WriteLine(string.Format("Font {0} , size {1}, style {2} generated to file {3}", fontName, fontSize, fontStyle, fullPath));
            }
        }

        private static string GetFontName(FontInfo info)
        {
            return info.FontFamily.Source;
        }

        private static float GetFontSize(FontInfo info)
        {
            float fontSize = (float)info.FontSize * 72f / 96f;
            return fontSize;
        }

        private static string GetFontAssetName(string fontName, float fontSize, string fontStyle)
        {
            return fontName.Replace(" ", "_") + "_" + fontSize.ToString(CultureInfo.InvariantCulture) + "_" + fontStyle.Replace(" ", "_").Replace(",", "_");
        }

        private static string GetFontStyle(FontInfo info)
        {
            // the same rule as the generated FontStyle and the runtime lookup: 600 and up is bold
            bool bold = CodeComHelper.IsBold(info.FontWeight);
            bool italic = info.FontStyle != FontStyles.Normal;
            if (bold && italic)
            {
                return "Bold, Italic";
            }

            return bold ? "Bold" : italic ? "Italic" : "Regular";
        }
    }
}
