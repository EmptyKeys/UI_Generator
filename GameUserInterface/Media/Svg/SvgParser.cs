using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace EmptyKeys.UserInterface.Media.Svg
{
    /// <summary>
    /// An element of the SVG document: its local name, its attributes (xlink:href as href) and children.
    /// </summary>
    internal sealed class SvgElement
    {
        public string Name;
        public SvgElement Parent;
        public readonly Dictionary<string, string> Attributes = new Dictionary<string, string>();
        public readonly List<SvgElement> Children = new List<SvgElement>();
        public readonly StringBuilder Text = new StringBuilder();

        public string Get(string name)
        {
            string value;
            return Attributes.TryGetValue(name, out value) ? value : null;
        }
    }

    /// <summary>
    /// Reads an SVG document (static SVG 1.1 / SVG 2 shapes): svg, g, path, rect, circle, ellipse, line, polyline,
    /// polygon, use, symbol, defs, linearGradient, radialGradient, clipPath and style. Styles come from presentation
    /// attributes, style sheets (selectors of an element name, an id and classes) and style attributes, inherited like
    /// in SVG. Text, images, masks, patterns, markers and filters are left out.
    /// </summary>
    internal sealed class SvgParser
    {
        private const string SvgNamespace = "http://www.w3.org/2000/svg";
        private const string XLinkNamespace = "http://www.w3.org/1999/xlink";
        private const long MaxCharactersInDocument = 16 * 1024 * 1024;
        private const int MaxUseDepth = 16;

        // use elements can multiply what a small document draws: more nodes than this is not a drawing
        private const int MaxNodes = 100000;

        // DtdProcessing.Parse: the portable contract leaves it out, the runtimes have it
        private const DtdProcessing ParseDtd = (DtdProcessing)2;

        private static readonly HashSet<string> Properties = new HashSet<string>
        {
            "fill", "fill-opacity", "fill-rule", "stroke", "stroke-width", "stroke-opacity", "stroke-linecap",
            "stroke-linejoin", "stroke-miterlimit", "stroke-dasharray", "stroke-dashoffset", "opacity", "display",
            "visibility", "color", "clip-path", "clip-rule", "stop-color", "stop-opacity", "transform", "font-size"
        };

        private static readonly HashSet<string> Inherited = new HashSet<string>
        {
            "fill", "fill-opacity", "fill-rule", "stroke", "stroke-width", "stroke-opacity", "stroke-linecap",
            "stroke-linejoin", "stroke-miterlimit", "stroke-dasharray", "stroke-dashoffset", "visibility", "color",
            "clip-rule", "font-size"
        };

        // the SVG 1.1 features of requiredFeatures that the drawings have (no text, images, markers, patterns, masks,
        // filters, animation, scripts or foreign objects)
        private const string FeaturePrefix = "http://www.w3.org/TR/SVG11/feature#";

        private static readonly HashSet<string> Features = new HashSet<string>
        {
            "CoreAttribute", "Structure", "BasicStructure", "ContainerAttribute", "ConditionalProcessing", "Style",
            "ViewportAttribute", "Shape", "PaintAttribute", "BasicPaintAttribute", "OpacityAttribute",
            "GraphicsAttribute", "BasicGraphicsAttribute", "Gradient", "Clip", "BasicClip", "XlinkAttribute",
            "ExternalResourcesRequired", "Hyperlinking", "DocumentEventsAttribute", "GraphicalEventsAttribute",
            "AnimationEventsAttribute"
        };

        // the font size without one set (medium), for em and ex
        private const double DefaultFontSize = 16;

        private static readonly Dictionary<string, string> NoStyle = new Dictionary<string, string>();

        private readonly Dictionary<string, SvgElement> ids = new Dictionary<string, SvgElement>();
        private readonly List<CssRule> rules = new List<CssRule>();
        private double viewportWidth = 100;
        private double viewportHeight = 100;
        private int useDepth;
        private int nodeCount;

        // the font size of the element whose lengths are read (em is this, ex half of it)
        private double fontSize = DefaultFontSize;

        // the svg element a use element draws, with the width and height of the use element instead of its own
        private SvgElement usedSvg;
        private string usedSvgWidth;
        private string usedSvgHeight;

        private SvgParser()
        {
        }

        /// <summary>
        /// Reads the document from the stream (its encoding from the XML declaration).
        /// </summary>
        /// <exception cref="FormatException">The stream is not an SVG document.</exception>
        public static SvgDocument Parse(Stream stream)
        {
            return new SvgParser().Build(ReadTree(settings => XmlReader.Create(stream, settings)));
        }

        /// <summary>
        /// Reads the document from the text.
        /// </summary>
        /// <exception cref="FormatException">The text is not an SVG document.</exception>
        public static SvgDocument Parse(TextReader reader)
        {
            return new SvgParser().Build(ReadTree(settings => XmlReader.Create(reader, settings)));
        }

        private static SvgElement ReadTree(Func<XmlReaderSettings, XmlReader> create)
        {
            XmlReaderSettings settings = new XmlReaderSettings
            {
                // SVG files often declare the SVG DTD and some (Illustrator) entities in the internal subset: the
                // internal subset is read, nothing external is fetched, entities expand to a limited size
                DtdProcessing = ParseDtd,
                XmlResolver = null,
                MaxCharactersFromEntities = MaxCharactersInDocument,
                IgnoreComments = true,
                IgnoreProcessingInstructions = true,
                MaxCharactersInDocument = MaxCharactersInDocument,
                CloseInput = false
            };

            SvgElement root = null;
            Stack<SvgElement> parents = new Stack<SvgElement>();
            try
            {
                using (XmlReader reader = create(settings))
                {
                    bool more = reader.Read();
                    while (more)
                    {
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                // elements of other namespaces (editor metadata) are left out
                                if (reader.NamespaceURI != SvgNamespace && reader.NamespaceURI.Length != 0)
                                {
                                    reader.Skip();
                                    more = !reader.EOF;
                                    continue;
                                }

                                SvgElement element = ReadElement(reader);
                                if (parents.Count > 0)
                                {
                                    element.Parent = parents.Peek();
                                    element.Parent.Children.Add(element);
                                }
                                else if (root == null)
                                {
                                    root = element;
                                }

                                if (!reader.IsEmptyElement)
                                {
                                    parents.Push(element);
                                }

                                break;
                            case XmlNodeType.EndElement:
                                if (parents.Count > 0)
                                {
                                    parents.Pop();
                                }

                                break;
                            case XmlNodeType.Text:
                            case XmlNodeType.CDATA:
                            case XmlNodeType.Whitespace:
                            case XmlNodeType.SignificantWhitespace:
                                if (parents.Count > 0)
                                {
                                    parents.Peek().Text.Append(reader.Value);
                                }

                                break;
                        }

                        more = reader.Read();
                    }
                }
            }
            catch (XmlException e)
            {
                throw new FormatException("The SVG document is not valid XML: " + e.Message, e);
            }

            if (root == null || root.Name != "svg")
            {
                throw new FormatException("The document is not an SVG document (its root element is not svg).");
            }

            return root;
        }

        private static SvgElement ReadElement(XmlReader reader)
        {
            SvgElement element = new SvgElement { Name = reader.LocalName };
            if (reader.MoveToFirstAttribute())
            {
                do
                {
                    string ns = reader.NamespaceURI;
                    if (ns.Length == 0)
                    {
                        element.Attributes[reader.LocalName] = reader.Value;
                    }
                    else if (ns == XLinkNamespace && reader.LocalName == "href" && !element.Attributes.ContainsKey("href"))
                    {
                        element.Attributes["href"] = reader.Value;
                    }
                }
                while (reader.MoveToNextAttribute());

                reader.MoveToElement();
            }

            return element;
        }

        private SvgDocument Build(SvgElement root)
        {
            Collect(root);

            SvgDocument document = new SvgDocument();
            Dictionary<string, string> style = Compute(root, NoStyle);
            fontSize = FontSize(style);
            double[] viewBox = ParseViewBox(root.Get("viewBox"));
            double width;
            double height;
            bool hasWidth = TryParseLength(root.Get("width"), double.NaN, out width) && width > 0;
            bool hasHeight = TryParseLength(root.Get("height"), double.NaN, out height) && height > 0;
            if (viewBox != null)
            {
                if (!hasWidth && !hasHeight)
                {
                    width = viewBox[2];
                    height = viewBox[3];
                }
                else if (!hasWidth)
                {
                    width = height * viewBox[2] / viewBox[3];
                }
                else if (!hasHeight)
                {
                    height = width * viewBox[3] / viewBox[2];
                }

                hasWidth = hasHeight = true;
                viewportWidth = viewBox[2];
                viewportHeight = viewBox[3];
            }
            else if (hasWidth && hasHeight)
            {
                viewportWidth = width;
                viewportHeight = height;
            }

            if (hasWidth && hasHeight)
            {
                document.Width = width;
                document.Height = height;
            }

            SvgGroup group = new SvgGroup();
            AddChildren(group, root, style);
            if (viewBox != null)
            {
                double[] transform = ViewBoxTransform(viewBox, root.Get("preserveAspectRatio"), width, height);
                group.Transform = IsIdentity(transform) ? null : transform;
            }

            // the transform, opacity and clip-path of the svg element apply around its view box
            if (Get(style, "transform") != null || Get(style, "opacity") != null || Get(style, "clip-path") != null)
            {
                SvgGroup outer = new SvgGroup();
                outer.Children.Add(group);
                group = (SvgGroup)ApplyNodeProperties(outer, style);
            }

            document.Root = group;
            return document;
        }

        // the elements with ids and the style sheets
        private void Collect(SvgElement element)
        {
            string id = element.Get("id");
            if (!string.IsNullOrEmpty(id) && !ids.ContainsKey(id))
            {
                ids.Add(id, element);
            }

            if (element.Name == "style")
            {
                string type = element.Get("type");
                if (type == null || type.Trim() == "text/css")
                {
                    ParseStyleSheet(element.Text.ToString());
                }
            }

            foreach (SvgElement child in element.Children)
            {
                Collect(child);
            }
        }

        private void AddChildren(SvgGroup group, SvgElement element, Dictionary<string, string> style)
        {
            foreach (SvgElement child in element.Children)
            {
                SvgNode node = BuildNode(child, style);
                if (node != null)
                {
                    group.Children.Add(node);
                }
            }
        }

        private SvgNode BuildNode(SvgElement element, Dictionary<string, string> parentStyle)
        {
            switch (element.Name)
            {
                case "g":
                case "a":
                case "switch":
                case "svg":
                case "use":
                case "path":
                case "rect":
                case "circle":
                case "ellipse":
                case "line":
                case "polyline":
                case "polygon":
                    break;
                default:
                    // defs, symbol, gradients, clip paths, style, title, ... draw nothing where they are
                    return null;
            }

            if (!PassesConditions(element))
            {
                return null;
            }

            Dictionary<string, string> style = Compute(element, parentStyle);
            if (Get(style, "display") == "none")
            {
                return null;
            }

            if (++nodeCount > MaxNodes)
            {
                throw new FormatException("The SVG document draws more than " + MaxNodes + " elements (use elements count each time they draw).");
            }

            // the lengths of the element are read with its font size, its children set their own
            double outerFontSize = fontSize;
            fontSize = FontSize(style);
            try
            {
                SvgNode node;
                switch (element.Name)
                {
                    case "g":
                    case "a":
                        SvgGroup group = new SvgGroup();
                        AddChildren(group, element, style);
                        node = group;
                        break;
                    case "switch":
                        // the first child whose conditions pass is drawn (nothing when it is an element that draws
                        // nothing here, like text)
                        SvgGroup chosen = new SvgGroup();
                        foreach (SvgElement child in element.Children)
                        {
                            if (child.Name == "desc" || child.Name == "title" || child.Name == "metadata" || !PassesConditions(child))
                            {
                                continue;
                            }

                            SvgNode childNode = BuildNode(child, style);
                            if (childNode != null)
                            {
                                chosen.Children.Add(childNode);
                            }

                            break;
                        }

                        node = chosen;
                        break;
                    case "svg":
                        node = BuildNestedSvg(element, style);
                        break;
                    case "use":
                        node = BuildUse(element, style);
                        break;
                    default:
                        node = BuildShape(element, style, false);
                        break;
                }

                if (node == null)
                {
                    return null;
                }

                return ApplyNodeProperties(node, style);
            }
            finally
            {
                fontSize = outerFontSize;
            }
        }

        /// <summary>
        /// Conditional processing: an element is drawn only when requiredFeatures names features the drawings have
        /// (SVG 1.1 feature strings), requiredExtensions is not there (no extension is supported) and systemLanguage
        /// names the language of the current UI culture. A missing attribute passes, an empty one fails.
        /// </summary>
        private static bool PassesConditions(SvgElement element)
        {
            string features = element.Get("requiredFeatures");
            if (features != null)
            {
                string[] list = features.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (list.Length == 0)
                {
                    return false;
                }

                foreach (string feature in list)
                {
                    if (!feature.StartsWith(FeaturePrefix, StringComparison.Ordinal) || !Features.Contains(feature.Substring(FeaturePrefix.Length)))
                    {
                        return false;
                    }
                }
            }

            if (element.Get("requiredExtensions") != null)
            {
                return false;
            }

            string languages = element.Get("systemLanguage");
            if (languages != null)
            {
                CultureInfo culture = CultureInfo.CurrentUICulture;
                string[] user = { culture.Name, culture.TwoLetterISOLanguageName };
                foreach (string part in languages.Split(','))
                {
                    // a language of the user is the tag or its start up to a hyphen (en for en-US)
                    string tag = part.Trim();
                    foreach (string language in user)
                    {
                        if (language.Length > 0 && tag.Length > 0
                            && (string.Equals(tag, language, StringComparison.OrdinalIgnoreCase)
                                || tag.StartsWith(language + "-", StringComparison.OrdinalIgnoreCase)))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }

            return true;
        }

        // the transform (the attribute or the CSS property), opacity and clip-path of the element on its node; a node
        // that has a clip already gets a group around it for the clip-path
        private SvgNode ApplyNodeProperties(SvgNode node, Dictionary<string, string> style)
        {
            string clipPath = Get(style, "clip-path");
            SvgClip clip = clipPath != null && clipPath != "none" ? BuildClip(clipPath) : null;
            if (clip != null && node.Clip != null)
            {
                SvgGroup wrapper = new SvgGroup();
                wrapper.Children.Add(node);
                node = wrapper;
            }

            double[] transform = ParseTransform(CssTransform(Get(style, "transform")));
            if (transform != null)
            {
                node.Transform = node.Transform == null ? transform : Multiply(transform, node.Transform);
            }

            double opacity;
            if (TryParseOpacity(Get(style, "opacity"), out opacity))
            {
                node.Opacity = opacity;
            }

            if (clip != null)
            {
                node.Clip = clip;
            }

            return node;
        }

        // a transform written as a CSS property has units: px for lengths, deg, rad, grad and turn for angles (as
        // degrees); another unit makes it a transform this parser does not read (null)
        private static string CssTransform(string text)
        {
            if (text == null)
            {
                return null;
            }

            StringBuilder result = new StringBuilder(text.Length);
            int position = 0;
            while (position < text.Length)
            {
                char c = text[position];
                bool numberStart = char.IsDigit(c) || c == '.' || ((c == '-' || c == '+') && position + 1 < text.Length);
                int end = numberStart ? ScanNumber(text, position) : position;
                if (end == position)
                {
                    result.Append(c);
                    position++;
                    continue;
                }

                double value;
                if (!double.TryParse(text.Substring(position, end - position), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                    || double.IsNaN(value) || double.IsInfinity(value))
                {
                    return null;
                }

                int unitEnd = end;
                while (unitEnd < text.Length && (char.IsLetter(text[unitEnd]) || text[unitEnd] == '%'))
                {
                    unitEnd++;
                }

                switch (text.Substring(end, unitEnd - end).ToLowerInvariant())
                {
                    case "":
                    case "px":
                    case "deg":
                        break;
                    case "rad":
                        value *= 180 / Math.PI;
                        break;
                    case "grad":
                        value *= 0.9;
                        break;
                    case "turn":
                        value *= 360;
                        break;
                    default:
                        return null;
                }

                // a space after the number: a unit may have been its only separator from the next one
                result.Append(value.ToString("R", CultureInfo.InvariantCulture)).Append(' ');
                position = unitEnd;
            }

            return result.ToString();
        }

        // a nested svg element: its own viewport at x, y with its view box
        private SvgNode BuildNestedSvg(SvgElement element, Dictionary<string, string> style)
        {
            // a use element that draws the svg element sets its size (when it has one)
            string widthText = element.Get("width");
            string heightText = element.Get("height");
            if (element == usedSvg)
            {
                widthText = usedSvgWidth ?? widthText;
                heightText = usedSvgHeight ?? heightText;
                usedSvg = null;
            }

            double width = Length(widthText, viewportWidth, viewportWidth);
            double height = Length(heightText, viewportHeight, viewportHeight);
            double[] viewBox = ParseViewBox(element.Get("viewBox"));
            SvgGroup content = new SvgGroup();
            AddViewportChildren(content, element, style, viewBox, width, height);
            if (!ShowViewport(content, viewBox, element.Get("preserveAspectRatio"), width, height))
            {
                return null;
            }

            double x = Length(element.Get("x"), viewportWidth, 0);
            double y = Length(element.Get("y"), viewportHeight, 0);
            if (x == 0 && y == 0)
            {
                return content;
            }

            SvgGroup moved = new SvgGroup { Transform = Translate(x, y) };
            moved.Children.Add(content);
            return moved;
        }

        // the children of a new viewport: percentages in them are of its view box (or its size without one)
        private void AddViewportChildren(SvgGroup group, SvgElement element, Dictionary<string, string> style, double[] viewBox, double width, double height)
        {
            double outerWidth = viewportWidth;
            double outerHeight = viewportHeight;
            viewportWidth = viewBox != null ? viewBox[2] : width;
            viewportHeight = viewBox != null ? viewBox[3] : height;
            try
            {
                AddChildren(group, element, style);
            }
            finally
            {
                viewportWidth = outerWidth;
                viewportHeight = outerHeight;
            }
        }

        // the content of a viewport of the size (a nested svg, a symbol): its view box scaled into the size, clipped
        // to the viewport (overflow is hidden); false when the size is not positive (nothing is drawn)
        private static bool ShowViewport(SvgGroup content, double[] viewBox, string preserveAspectRatio, double width, double height)
        {
            if (!(width > 0) || !(height > 0))
            {
                return false;
            }

            double clipX = 0;
            double clipY = 0;
            double clipWidth = width;
            double clipHeight = height;
            if (viewBox != null)
            {
                double[] transform = ViewBoxTransform(viewBox, preserveAspectRatio, width, height);
                content.Transform = IsIdentity(transform) ? null : transform;

                // the viewport in the units of the view box
                clipX = -transform[4] / transform[0];
                clipY = -transform[5] / transform[3];
                clipWidth = width / transform[0];
                clipHeight = height / transform[3];
            }

            content.Clip = new SvgClip();
            content.Clip.Shapes.Add(new SvgShape
            {
                PathData = "M" + Pair(clipX, clipY) + " H" + Number(clipX + clipWidth) + " V" + Number(clipY + clipHeight) + " H" + Number(clipX) + " Z"
            });
            return true;
        }

        // use: the referenced element drawn at x, y with the style of the use element
        private SvgNode BuildUse(SvgElement element, Dictionary<string, string> style)
        {
            SvgElement target = Reference(element.Get("href"));
            if (target == null || useDepth >= MaxUseDepth || IsAncestor(target, element))
            {
                return null;
            }

            useDepth++;
            try
            {
                SvgNode node;
                if (target.Name == "symbol")
                {
                    Dictionary<string, string> symbolStyle = Compute(target, style);
                    if (Get(symbolStyle, "display") == "none")
                    {
                        return null;
                    }

                    // the viewport of the symbol is the width and height of the use element, 100% by default
                    double width = Length(element.Get("width"), viewportWidth, viewportWidth);
                    double height = Length(element.Get("height"), viewportHeight, viewportHeight);
                    double[] viewBox = ParseViewBox(target.Get("viewBox"));
                    SvgGroup group = new SvgGroup();
                    AddViewportChildren(group, target, symbolStyle, viewBox, width, height);
                    if (!ShowViewport(group, viewBox, target.Get("preserveAspectRatio"), width, height))
                    {
                        return null;
                    }

                    node = group;
                }
                else
                {
                    if (target.Name == "svg")
                    {
                        // the width and height of the use element replace those of the svg element it draws
                        usedSvg = target;
                        usedSvgWidth = element.Get("width");
                        usedSvgHeight = element.Get("height");
                    }

                    try
                    {
                        node = BuildNode(target, style);
                    }
                    finally
                    {
                        usedSvg = null;
                    }
                }

                if (node == null)
                {
                    return null;
                }

                double x = Length(element.Get("x"), viewportWidth, 0);
                double y = Length(element.Get("y"), viewportHeight, 0);
                if (x != 0 || y != 0)
                {
                    // the referenced node keeps its own transform, inside the translation of the use element
                    SvgGroup wrapper = new SvgGroup { Transform = Translate(x, y) };
                    wrapper.Children.Add(node);
                    node = wrapper;
                }
                else if (node.Transform != null || node.Clip != null || node.Opacity < 1)
                {
                    SvgGroup wrapper = new SvgGroup();
                    wrapper.Children.Add(node);
                    node = wrapper;
                }

                return node;
            }
            finally
            {
                useDepth--;
            }
        }

        private static bool IsAncestor(SvgElement candidate, SvgElement element)
        {
            for (SvgElement current = element; current != null; current = current.Parent)
            {
                if (current == candidate)
                {
                    return true;
                }
            }

            return false;
        }

        private SvgElement Reference(string reference)
        {
            if (reference == null)
            {
                return null;
            }

            reference = reference.Trim();
            if (reference.StartsWith("url(", StringComparison.Ordinal))
            {
                int close = reference.IndexOf(')');
                reference = close > 4 ? reference.Substring(4, close - 4).Trim().Trim('\'', '"') : string.Empty;
            }

            if (!reference.StartsWith("#", StringComparison.Ordinal))
            {
                return null;
            }

            SvgElement target;
            return ids.TryGetValue(reference.Substring(1), out target) ? target : null;
        }

        private SvgShape BuildShape(SvgElement element, Dictionary<string, string> style, bool forClip)
        {
            string data = ShapeData(element);
            if (string.IsNullOrEmpty(data))
            {
                return null;
            }

            SvgShape shape = new SvgShape { PathData = data };
            if (forClip)
            {
                shape.EvenOdd = Get(style, "clip-rule") == "evenodd";
                return shape;
            }

            string visibility = Get(style, "visibility");
            if (visibility == "hidden" || visibility == "collapse")
            {
                return null;
            }

            shape.EvenOdd = Get(style, "fill-rule") == "evenodd";
            shape.Fill = Paint(Get(style, "fill") ?? "black", Get(style, "fill-opacity"), style);
            shape.Stroke = Paint(Get(style, "stroke"), Get(style, "stroke-opacity"), style);
            if (shape.Stroke != null)
            {
                double diagonal = Math.Sqrt((viewportWidth * viewportWidth + viewportHeight * viewportHeight) / 2);
                shape.StrokeWidth = Length(Get(style, "stroke-width"), diagonal, 1);
                if (!(shape.StrokeWidth > 0))
                {
                    shape.Stroke = null;
                }
                else
                {
                    shape.LineCap = Keyword(Get(style, "stroke-linecap"), "butt", "butt", "round", "square");
                    shape.LineJoin = Keyword(Get(style, "stroke-linejoin"), "miter", "miter", "round", "bevel", "miter-clip", "arcs");
                    if (shape.LineJoin == "miter-clip" || shape.LineJoin == "arcs")
                    {
                        shape.LineJoin = "miter";
                    }

                    double miterLimit;
                    if (TryParseNumber(Get(style, "stroke-miterlimit"), out miterLimit) && miterLimit >= 1)
                    {
                        shape.MiterLimit = miterLimit;
                    }

                    shape.Dashes = ParseDashes(Get(style, "stroke-dasharray"), diagonal);
                    if (shape.Dashes != null)
                    {
                        shape.DashOffset = Length(Get(style, "stroke-dashoffset"), diagonal, 0);
                    }
                }
            }

            if (shape.Fill == null && shape.Stroke == null)
            {
                return null;
            }

            return shape;
        }

        private SvgClip BuildClip(string value)
        {
            SvgElement clipPath = Reference(value);
            SvgClip clip = new SvgClip();
            if (clipPath == null || clipPath.Name != "clipPath")
            {
                // a reference to nothing clips nothing
                return null;
            }

            if (clipPath.Get("clipPathUnits") == "objectBoundingBox")
            {
                // not supported: the clip is left out
                return null;
            }

            double[] clipTransform = ParseTransform(clipPath.Get("transform"));
            Dictionary<string, string> clipStyle = Compute(clipPath, NoStyle);
            foreach (SvgElement child in clipPath.Children)
            {
                AddClipShape(clip, child, clipStyle, clipTransform, 0);
            }

            return clip;
        }

        private void AddClipShape(SvgClip clip, SvgElement element, Dictionary<string, string> parentStyle, double[] transform, int depth)
        {
            if (!PassesConditions(element))
            {
                return;
            }

            Dictionary<string, string> style = Compute(element, parentStyle);
            if (Get(style, "display") == "none")
            {
                return;
            }

            double outerFontSize = fontSize;
            fontSize = FontSize(style);
            try
            {
                AddClipShapeContent(clip, element, style, transform, depth);
            }
            finally
            {
                fontSize = outerFontSize;
            }
        }

        // the shape of a clip path child whose conditions passed, with its computed style
        private void AddClipShapeContent(SvgClip clip, SvgElement element, Dictionary<string, string> style, double[] transform, int depth)
        {
            double[] own = ParseTransform(element.Get("transform"));
            double[] combined = own == null ? transform : transform == null ? own : Multiply(transform, own);
            if (element.Name == "use")
            {
                SvgElement target = Reference(element.Get("href"));
                if (target != null && depth < MaxUseDepth)
                {
                    double x = Length(element.Get("x"), viewportWidth, 0);
                    double y = Length(element.Get("y"), viewportHeight, 0);
                    double[] translated = x != 0 || y != 0 ? (combined == null ? Translate(x, y) : Multiply(combined, Translate(x, y))) : combined;
                    AddClipShape(clip, target, style, translated, depth + 1);
                }

                return;
            }

            SvgShape shape = BuildShape(element, style, true);
            if (shape != null)
            {
                shape.Transform = combined;
                clip.Shapes.Add(shape);
            }
        }

        // the outline of a shape element as path markup
        private string ShapeData(SvgElement element)
        {
            switch (element.Name)
            {
                case "path":
                    string d = element.Get("d");
                    return d == null ? null : ValidPathData(CollapseWhitespace(d));
                case "rect":
                    return RectData(element);
                case "circle":
                    double r = Length(element.Get("r"), Math.Sqrt((viewportWidth * viewportWidth + viewportHeight * viewportHeight) / 2), 0);
                    return EllipseData(Length(element.Get("cx"), viewportWidth, 0), Length(element.Get("cy"), viewportHeight, 0), r, r);
                case "ellipse":
                    return EllipseData(Length(element.Get("cx"), viewportWidth, 0), Length(element.Get("cy"), viewportHeight, 0),
                        Length(element.Get("rx"), viewportWidth, 0), Length(element.Get("ry"), viewportHeight, 0));
                case "line":
                    return "M" + Pair(Length(element.Get("x1"), viewportWidth, 0), Length(element.Get("y1"), viewportHeight, 0)) +
                        " L" + Pair(Length(element.Get("x2"), viewportWidth, 0), Length(element.Get("y2"), viewportHeight, 0));
                case "polyline":
                case "polygon":
                    List<double> points = ParseNumbers(element.Get("points"));
                    if (points.Count < 4)
                    {
                        return null;
                    }

                    StringBuilder builder = new StringBuilder();
                    builder.Append('M').Append(Pair(points[0], points[1])).Append(" L");
                    for (int i = 2; i + 1 < points.Count; i += 2)
                    {
                        builder.Append(' ').Append(Pair(points[i], points[i + 1]));
                    }

                    if (element.Name == "polygon")
                    {
                        builder.Append(" Z");
                    }

                    return builder.ToString();
                default:
                    return null;
            }
        }

        private string RectData(SvgElement element)
        {
            double x = Length(element.Get("x"), viewportWidth, 0);
            double y = Length(element.Get("y"), viewportHeight, 0);
            double width = Length(element.Get("width"), viewportWidth, 0);
            double height = Length(element.Get("height"), viewportHeight, 0);
            if (!(width > 0) || !(height > 0))
            {
                return null;
            }

            double rx;
            double ry;
            bool hasRx = TryParseLength(element.Get("rx"), viewportWidth, out rx) && rx >= 0;
            bool hasRy = TryParseLength(element.Get("ry"), viewportHeight, out ry) && ry >= 0;
            if (!hasRx)
            {
                rx = hasRy ? ry : 0;
            }

            if (!hasRy)
            {
                ry = rx;
            }

            rx = Math.Min(rx, width / 2);
            ry = Math.Min(ry, height / 2);
            if (rx <= 0 || ry <= 0)
            {
                return "M" + Pair(x, y) + " H" + Number(x + width) + " V" + Number(y + height) + " H" + Number(x) + " Z";
            }

            string radii = " A" + Pair(rx, ry) + " 0 0 1 ";
            return "M" + Pair(x + rx, y) + " H" + Number(x + width - rx) + radii + Pair(x + width, y + ry) +
                " V" + Number(y + height - ry) + radii + Pair(x + width - rx, y + height) +
                " H" + Number(x + rx) + radii + Pair(x, y + height - ry) +
                " V" + Number(y + ry) + radii + Pair(x + rx, y) + " Z";
        }

        // from the rightmost point clockwise, in four quarters
        private static string EllipseData(double cx, double cy, double rx, double ry)
        {
            if (!(rx > 0) || !(ry > 0))
            {
                return null;
            }

            string radii = " A" + Pair(rx, ry) + " 0 0 1 ";
            return "M" + Pair(cx + rx, cy) + radii + Pair(cx, cy + ry) + radii + Pair(cx - rx, cy) + radii + Pair(cx, cy - ry) + radii + Pair(cx + rx, cy) + " Z";
        }

        private SvgPaint Paint(string value, string opacityText, Dictionary<string, string> style)
        {
            if (value == null)
            {
                return null;
            }

            value = value.Trim();
            if (value.Length == 0 || value == "none")
            {
                return null;
            }

            double opacity;
            if (!TryParseOpacity(opacityText, out opacity))
            {
                opacity = 1;
            }

            if (value.StartsWith("url(", StringComparison.Ordinal))
            {
                SvgElement target = Reference(value);
                if (target != null && (target.Name == "linearGradient" || target.Name == "radialGradient"))
                {
                    SvgGradient gradient = BuildGradient(target, opacity);
                    if (gradient == null)
                    {
                        return null;
                    }

                    if (gradient.Stops.Count == 1)
                    {
                        return new SvgPaint { Color = gradient.Stops[0].Color };
                    }

                    return new SvgPaint { Gradient = gradient };
                }

                // the fallback after the reference
                int close = value.IndexOf(')');
                value = close >= 0 ? value.Substring(close + 1).Trim() : string.Empty;
                if (value.Length == 0 || value == "none")
                {
                    return null;
                }
            }

            SvgColor color;
            if (!TryParseColor(value, style, out color))
            {
                return null;
            }

            color.A = SvgColors.ToByte(color.A * opacity);
            return new SvgPaint { Color = color };
        }

        private static bool TryParseColor(string value, Dictionary<string, string> style, out SvgColor color)
        {
            if (value == "currentColor" || value == "currentcolor")
            {
                value = Get(style, "color") ?? "black";
                if (value == "currentColor" || value == "currentcolor")
                {
                    value = "black";
                }
            }

            return SvgColors.TryParse(value, out color);
        }

        // a gradient with the attributes and stops of the gradients it references (href) where it has none
        private SvgGradient BuildGradient(SvgElement element, double opacity)
        {
            List<SvgElement> chain = new List<SvgElement>();
            for (SvgElement current = element; current != null && chain.Count < MaxUseDepth && !chain.Contains(current); current = Reference(current.Get("href")))
            {
                if (current.Name == "linearGradient" || current.Name == "radialGradient")
                {
                    chain.Add(current);
                }
            }

            Func<string, string> attribute = name =>
            {
                foreach (SvgElement link in chain)
                {
                    string value = link.Get(name);
                    if (value != null)
                    {
                        return value;
                    }
                }

                return null;
            };

            SvgGradient gradient = new SvgGradient
            {
                IsRadial = element.Name == "radialGradient",
                UserSpaceUnits = attribute("gradientUnits") == "userSpaceOnUse",
                Spread = Keyword(attribute("spreadMethod"), "pad", "pad", "reflect", "repeat")
            };

            // the gradientTransform moves the points; a radial gradient takes the scale of its axes (not a rotation)
            double[] m = ParseTransform(attribute("gradientTransform"));

            if (gradient.IsRadial)
            {
                double diagonal = Math.Sqrt((viewportWidth * viewportWidth + viewportHeight * viewportHeight) / 2);
                gradient.CX = GradientCoordinate(attribute("cx") ?? "50%", gradient.UserSpaceUnits, viewportWidth);
                gradient.CY = GradientCoordinate(attribute("cy") ?? "50%", gradient.UserSpaceUnits, viewportHeight);
                double r = GradientCoordinate(attribute("r") ?? "50%", gradient.UserSpaceUnits, diagonal);
                string fx = attribute("fx");
                string fy = attribute("fy");
                gradient.FX = fx != null ? GradientCoordinate(fx, gradient.UserSpaceUnits, viewportWidth) : gradient.CX;
                gradient.FY = fy != null ? GradientCoordinate(fy, gradient.UserSpaceUnits, viewportHeight) : gradient.CY;
                gradient.RX = r;
                gradient.RY = r;

                // a focus outside the circle moves onto it, on the line from the center (just inside, so the
                // gradient around the focus stays a cone of half a turn)
                double focusX = gradient.FX - gradient.CX;
                double focusY = gradient.FY - gradient.CY;
                double distance = Math.Sqrt(focusX * focusX + focusY * focusY);
                if (distance > r)
                {
                    double scale = r * 0.999 / distance;
                    gradient.FX = gradient.CX + focusX * scale;
                    gradient.FY = gradient.CY + focusY * scale;
                }

                if (m != null)
                {
                    TransformPoint(m, ref gradient.CX, ref gradient.CY);
                    TransformPoint(m, ref gradient.FX, ref gradient.FY);
                    gradient.RX = r * Math.Sqrt(m[0] * m[0] + m[1] * m[1]);
                    gradient.RY = r * Math.Sqrt(m[2] * m[2] + m[3] * m[3]);
                }
            }
            else
            {
                gradient.X1 = GradientCoordinate(attribute("x1") ?? "0%", gradient.UserSpaceUnits, viewportWidth);
                gradient.Y1 = GradientCoordinate(attribute("y1") ?? "0%", gradient.UserSpaceUnits, viewportHeight);
                gradient.X2 = GradientCoordinate(attribute("x2") ?? "100%", gradient.UserSpaceUnits, viewportWidth);
                gradient.Y2 = GradientCoordinate(attribute("y2") ?? "0%", gradient.UserSpaceUnits, viewportHeight);
                if (m != null)
                {
                    TransformPoint(m, ref gradient.X1, ref gradient.Y1);
                    TransformPoint(m, ref gradient.X2, ref gradient.Y2);
                }
            }

            // the stops of the first gradient in the chain that has any
            foreach (SvgElement link in chain)
            {
                double previous = 0;
                foreach (SvgElement child in link.Children)
                {
                    if (child.Name != "stop")
                    {
                        continue;
                    }

                    // the computed style of the stop where it is in the document (color for currentColor comes from
                    // its ancestors)
                    Dictionary<string, string> stopStyle = ComputedStyle(child);
                    double offset = 0;
                    string offsetText = child.Get("offset");
                    if (offsetText != null)
                    {
                        offsetText = offsetText.Trim();
                        bool percent = offsetText.EndsWith("%", StringComparison.Ordinal);
                        if (TryParseNumber(percent ? offsetText.Substring(0, offsetText.Length - 1) : offsetText, out offset) && percent)
                        {
                            offset /= 100;
                        }
                    }

                    // offsets stay between 0 and 1 and never go back
                    offset = Math.Max(previous, Math.Max(0, Math.Min(1, offset)));
                    previous = offset;
                    SvgColor color;
                    if (!TryParseColor(Get(stopStyle, "stop-color") ?? "black", stopStyle, out color))
                    {
                        color = new SvgColor(0, 0, 0, 255);
                    }

                    double stopOpacity;
                    if (!TryParseOpacity(Get(stopStyle, "stop-opacity"), out stopOpacity))
                    {
                        stopOpacity = 1;
                    }

                    color.A = SvgColors.ToByte(color.A * stopOpacity * opacity);
                    gradient.Stops.Add(new SvgGradientStop { Offset = offset, Color = color });
                }

                if (gradient.Stops.Count > 0)
                {
                    break;
                }
            }

            return gradient.Stops.Count > 0 ? gradient : null;
        }

        private static void TransformPoint(double[] m, ref double x, ref double y)
        {
            double transformedX = m[0] * x + m[2] * y + m[4];
            y = m[1] * x + m[3] * y + m[5];
            x = transformedX;
        }

        // a fraction of the bounds (a number or a percentage), or with user space units a length
        private double GradientCoordinate(string text, bool userSpace, double reference)
        {
            text = text.Trim();
            if (!userSpace)
            {
                double value;
                bool percent = text.EndsWith("%", StringComparison.Ordinal);
                if (TryParseNumber(percent ? text.Substring(0, text.Length - 1) : text, out value))
                {
                    return percent ? value / 100 : value;
                }

                return 0;
            }

            return Length(text, reference, 0);
        }

        // the dash lengths, null for a solid stroke; an odd count repeats
        private double[] ParseDashes(string text, double reference)
        {
            if (text == null)
            {
                return null;
            }

            text = text.Trim();
            if (text.Length == 0 || text == "none")
            {
                return null;
            }

            string[] parts = text.Split(new[] { ',', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            List<double> dashes = new List<double>();
            double sum = 0;
            foreach (string part in parts)
            {
                double value;
                if (!TryParseLength(part, reference, out value) || value < 0)
                {
                    return null;
                }

                dashes.Add(value);
                sum += value;
            }

            if (dashes.Count == 0 || !(sum > 0))
            {
                return null;
            }

            if (dashes.Count % 2 == 1)
            {
                dashes.AddRange(dashes.ToArray());
            }

            return dashes.ToArray();
        }

        private static string Keyword(string value, string fallback, params string[] allowed)
        {
            if (value == null)
            {
                return fallback;
            }

            value = value.Trim();
            foreach (string keyword in allowed)
            {
                if (value == keyword)
                {
                    return keyword;
                }
            }

            return fallback;
        }

        private static string Get(Dictionary<string, string> style, string name)
        {
            string value;
            return style.TryGetValue(name, out value) ? value : null;
        }

        // the computed style of an element from the root of the document down to it
        private Dictionary<string, string> ComputedStyle(SvgElement element)
        {
            return Compute(element, element.Parent != null ? ComputedStyle(element.Parent) : NoStyle);
        }

        // the computed style: the inherited properties of the parent, then what the element declares ("inherit" takes
        // the value of the parent)
        private Dictionary<string, string> Compute(SvgElement element, Dictionary<string, string> parentStyle)
        {
            Dictionary<string, string> style = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> entry in parentStyle)
            {
                if (Inherited.Contains(entry.Key))
                {
                    style[entry.Key] = entry.Value;
                }
            }

            foreach (KeyValuePair<string, string> entry in Declared(element))
            {
                if (entry.Value == "inherit")
                {
                    string parentValue;
                    if (parentStyle.TryGetValue(entry.Key, out parentValue))
                    {
                        style[entry.Key] = parentValue;
                    }
                    else
                    {
                        style.Remove(entry.Key);
                    }
                }
                else if (entry.Key == "font-size")
                {
                    // computed in pixels, relative sizes of the font size of the parent
                    double size;
                    if (TryParseFontSize(entry.Value, FontSize(parentStyle), out size))
                    {
                        style[entry.Key] = Number(size);
                    }
                }
                else
                {
                    style[entry.Key] = entry.Value;
                }
            }

            return style;
        }

        // the computed font size of the style in pixels
        private static double FontSize(Dictionary<string, string> style)
        {
            double size;
            return TryParseNumber(Get(style, "font-size"), out size) && size >= 0 ? size : DefaultFontSize;
        }

        // a font size: a keyword, larger or smaller than the parent, a length (em and ex of the parent) or a percentage
        // of the parent
        private static bool TryParseFontSize(string text, double parentSize, out double size)
        {
            switch (text.Trim().ToLowerInvariant())
            {
                case "xx-small":
                    size = 9;
                    return true;
                case "x-small":
                    size = 10;
                    return true;
                case "small":
                    size = 13;
                    return true;
                case "medium":
                    size = 16;
                    return true;
                case "large":
                    size = 18;
                    return true;
                case "x-large":
                    size = 24;
                    return true;
                case "xx-large":
                    size = 32;
                    return true;
                case "larger":
                    size = parentSize * 1.2;
                    return true;
                case "smaller":
                    size = parentSize / 1.2;
                    return true;
            }

            return TryParseLength(text, parentSize, parentSize, out size) && size >= 0;
        }

        // presentation attributes, then the rules of the style sheets that match (by specificity and order), then the
        // style attribute
        private Dictionary<string, string> Declared(SvgElement element)
        {
            Dictionary<string, string> declared = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> attribute in element.Attributes)
            {
                if (Properties.Contains(attribute.Key) && IsValid(attribute.Key, attribute.Value.Trim()))
                {
                    declared[attribute.Key] = attribute.Value.Trim();
                }
            }

            List<CssRule> matching = null;
            if (rules.Count > 0)
            {
                foreach (CssRule rule in rules)
                {
                    if (rule.Matches(element))
                    {
                        if (matching == null)
                        {
                            matching = new List<CssRule>();
                        }

                        matching.Add(rule);
                    }
                }

                if (matching != null)
                {
                    matching.Sort((a, b) => a.Specificity != b.Specificity ? a.Specificity.CompareTo(b.Specificity) : a.Order.CompareTo(b.Order));
                }
            }

            string inline = element.Get("style");
            List<CssDeclaration> inlineDeclarations = inline != null ? ParseDeclarations(inline) : null;

            // normal declarations, then !important ones (an important rule of a style sheet wins over the style attribute)
            for (int pass = 0; pass < 2; pass++)
            {
                bool important = pass == 1;
                if (matching != null)
                {
                    foreach (CssRule rule in matching)
                    {
                        Declare(declared, rule.Declarations, important);
                    }
                }

                if (inlineDeclarations != null)
                {
                    Declare(declared, inlineDeclarations, important);
                }
            }

            return declared;
        }

        private static void Declare(Dictionary<string, string> declared, List<CssDeclaration> declarations, bool important)
        {
            foreach (CssDeclaration declaration in declarations)
            {
                if (declaration.Important == important && IsValid(declaration.Name, declaration.Value))
                {
                    declared[declaration.Name] = declaration.Value;
                }
            }
        }

        // a paint that cannot be read is left out: the property keeps its inherited or default value
        private static bool IsValid(string name, string value)
        {
            if (name != "fill" && name != "stroke")
            {
                return true;
            }

            if (value == "none" || value == "inherit" || value == "currentColor" || value == "currentcolor" || value.StartsWith("url(", StringComparison.Ordinal))
            {
                return true;
            }

            SvgColor color;
            return SvgColors.TryParse(value, out color);
        }

        private struct CssDeclaration
        {
            public string Name;
            public string Value;
            public bool Important;
        }

        // a rule of the style sheets: compound selectors from left to right and the combinators between them (' '
        // descendant, '>' child, '+' next sibling, '~' a later sibling), its specificity and its place
        private sealed class CssRule
        {
            public readonly List<CssCompound> Compounds = new List<CssCompound>();
            public readonly List<char> Combinators = new List<char>();
            public int Specificity;
            public int Order;
            public List<CssDeclaration> Declarations;

            public bool Matches(SvgElement element)
            {
                return Matches(element, Compounds.Count - 1);
            }

            // whether the element matches the compound at the index and the elements around it the ones before
            private bool Matches(SvgElement element, int index)
            {
                if (!Compounds[index].Matches(element))
                {
                    return false;
                }

                if (index == 0)
                {
                    return true;
                }

                switch (Combinators[index - 1])
                {
                    case '>':
                        return element.Parent != null && Matches(element.Parent, index - 1);
                    case '+':
                        SvgElement previous = PreviousSibling(element);
                        return previous != null && Matches(previous, index - 1);
                    case '~':
                        for (SvgElement sibling = PreviousSibling(element); sibling != null; sibling = PreviousSibling(sibling))
                        {
                            if (Matches(sibling, index - 1))
                            {
                                return true;
                            }
                        }

                        return false;
                    default:
                        for (SvgElement ancestor = element.Parent; ancestor != null; ancestor = ancestor.Parent)
                        {
                            if (Matches(ancestor, index - 1))
                            {
                                return true;
                            }
                        }

                        return false;
                }
            }

            private static SvgElement PreviousSibling(SvgElement element)
            {
                if (element.Parent == null)
                {
                    return null;
                }

                List<SvgElement> siblings = element.Parent.Children;
                int index = siblings.IndexOf(element);
                return index > 0 ? siblings[index - 1] : null;
            }
        }

        // a compound selector: an element name (none for *), an id, classes, attribute tests and :first-child, all of
        // them on one element
        private sealed class CssCompound
        {
            public string Tag;
            public string Id;
            public readonly List<string> Classes = new List<string>();
            public readonly List<CssAttribute> Attributes = new List<CssAttribute>();
            public bool FirstChild;

            public bool Matches(SvgElement element)
            {
                if (Tag != null && Tag != element.Name)
                {
                    return false;
                }

                if (Id != null && Id != element.Get("id"))
                {
                    return false;
                }

                if (Classes.Count > 0)
                {
                    string classAttribute = element.Get("class");
                    if (classAttribute == null)
                    {
                        return false;
                    }

                    string[] classes = classAttribute.Split(Whitespace, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string required in Classes)
                    {
                        if (Array.IndexOf(classes, required) < 0)
                        {
                            return false;
                        }
                    }
                }

                foreach (CssAttribute attribute in Attributes)
                {
                    if (!attribute.Matches(element))
                    {
                        return false;
                    }
                }

                return !FirstChild || element.Parent == null || element.Parent.Children[0] == element;
            }
        }

        // an attribute test: [name] (it is there), [name=value], [name~=value] (one of its words), [name|=value] (the
        // value, or it and a hyphen at the start), [name^=value] (starts with), [name$=value] (ends with) and
        // [name*=value] (contains)
        private struct CssAttribute
        {
            public string Name;
            public string Operator;
            public string Value;

            public bool Matches(SvgElement element)
            {
                string actual = element.Get(Name);
                if (actual == null)
                {
                    return false;
                }

                switch (Operator)
                {
                    case null:
                        return true;
                    case "=":
                        return actual == Value;
                    case "~=":
                        return Value.Length > 0 && Array.IndexOf(actual.Split(Whitespace, StringSplitOptions.RemoveEmptyEntries), Value) >= 0;
                    case "|=":
                        return actual == Value || actual.StartsWith(Value + "-", StringComparison.Ordinal);
                    case "^=":
                        return Value.Length > 0 && actual.StartsWith(Value, StringComparison.Ordinal);
                    case "$=":
                        return Value.Length > 0 && actual.EndsWith(Value, StringComparison.Ordinal);
                    default:
                        return Value.Length > 0 && actual.IndexOf(Value, StringComparison.Ordinal) >= 0;
                }
            }
        }

        private static readonly char[] Whitespace = { ' ', '\t', '\r', '\n' };

        // the rules of a style sheet (see ParseSelector for the selectors it reads); at-rules are left out
        private void ParseStyleSheet(string text)
        {
            text = RemoveComments(text);
            int position = 0;
            while (position < text.Length)
            {
                int open = text.IndexOf('{', position);
                if (open < 0)
                {
                    break;
                }

                int depth = 1;
                int close = open + 1;
                while (close < text.Length && depth > 0)
                {
                    if (text[close] == '{')
                    {
                        depth++;
                    }
                    else if (text[close] == '}')
                    {
                        depth--;
                    }

                    close++;
                }

                string selectors = text.Substring(position, open - position);
                string body = text.Substring(open + 1, Math.Max(0, close - open - 2));
                position = close;

                // statement at-rules before the rule (@charset "utf-8"; @import url(...);) end at their semicolon
                int statementEnd = selectors.LastIndexOf(';');
                if (statementEnd >= 0)
                {
                    selectors = selectors.Substring(statementEnd + 1);
                }

                selectors = selectors.Trim();
                if (selectors.StartsWith("@", StringComparison.Ordinal))
                {
                    continue;
                }

                List<CssDeclaration> declarations = ParseDeclarations(body);
                foreach (string selector in SplitSelectors(selectors))
                {
                    CssRule rule = ParseSelector(selector);
                    if (rule != null)
                    {
                        rule.Order = rules.Count;
                        rule.Declarations = declarations;
                        rules.Add(rule);
                    }
                }
            }
        }

        // a selector of compound selectors and combinators; null when it has something this parser does not read
        // (other pseudo-classes, pseudo-elements, namespaces, escapes): such a rule is left out
        private static CssRule ParseSelector(string selector)
        {
            CssRule rule = new CssRule();
            int length = selector.Length;
            int i = 0;
            while (true)
            {
                CssCompound compound = new CssCompound();
                int start = i;
                while (i < length)
                {
                    char c = selector[i];
                    if (i == start && c == '*')
                    {
                        i++;
                    }
                    else if (i == start && IsNameStart(c))
                    {
                        int nameStart = i;
                        i = ScanName(selector, i);
                        compound.Tag = selector.Substring(nameStart, i - nameStart);
                        rule.Specificity += 1;
                    }
                    else if (c == '#' || c == '.')
                    {
                        int nameStart = ++i;
                        i = ScanName(selector, i);
                        if (i == nameStart)
                        {
                            return null;
                        }

                        string name = selector.Substring(nameStart, i - nameStart);
                        if (c == '#')
                        {
                            if (compound.Id != null && compound.Id != name)
                            {
                                return null;
                            }

                            compound.Id = name;
                            rule.Specificity += 10000;
                        }
                        else
                        {
                            compound.Classes.Add(name);
                            rule.Specificity += 100;
                        }
                    }
                    else if (c == '[')
                    {
                        CssAttribute attribute;
                        i = ParseAttributeSelector(selector, i, out attribute);
                        if (i < 0)
                        {
                            return null;
                        }

                        compound.Attributes.Add(attribute);
                        rule.Specificity += 100;
                    }
                    else if (c == ':')
                    {
                        int nameStart = ++i;
                        i = ScanName(selector, i);
                        if (!string.Equals(selector.Substring(nameStart, i - nameStart), "first-child", StringComparison.OrdinalIgnoreCase))
                        {
                            return null;
                        }

                        compound.FirstChild = true;
                        rule.Specificity += 100;
                    }
                    else
                    {
                        break;
                    }
                }

                if (i == start)
                {
                    return null;
                }

                rule.Compounds.Add(compound);

                // the combinator to the next compound: whitespace alone is a descendant
                int afterCompound = i;
                i = SkipWhitespace(selector, i);
                if (i == length)
                {
                    return rule;
                }

                char combinator = ' ';
                if (selector[i] == '>' || selector[i] == '+' || selector[i] == '~')
                {
                    combinator = selector[i];
                    i = SkipWhitespace(selector, i + 1);
                }
                else if (i == afterCompound)
                {
                    // something this parser does not read right after the compound
                    return null;
                }

                if (i == length)
                {
                    return null;
                }

                rule.Combinators.Add(combinator);
            }
        }

        // [name] or [name op value] with the value in quotes or a name; the position after it, -1 when it cannot be read
        private static int ParseAttributeSelector(string selector, int position, out CssAttribute attribute)
        {
            attribute = new CssAttribute();
            int i = SkipWhitespace(selector, position + 1);
            int nameStart = i;
            i = ScanName(selector, i);
            if (i == nameStart)
            {
                return -1;
            }

            attribute.Name = selector.Substring(nameStart, i - nameStart);
            i = SkipWhitespace(selector, i);
            if (i < selector.Length && selector[i] != ']')
            {
                if (selector[i] == '=')
                {
                    attribute.Operator = "=";
                    i++;
                }
                else if (i + 1 < selector.Length && "~|^$*".IndexOf(selector[i]) >= 0 && selector[i + 1] == '=')
                {
                    attribute.Operator = selector.Substring(i, 2);
                    i += 2;
                }
                else
                {
                    return -1;
                }

                i = SkipWhitespace(selector, i);
                if (i < selector.Length && (selector[i] == '"' || selector[i] == '\''))
                {
                    int close = selector.IndexOf(selector[i], i + 1);
                    if (close < 0)
                    {
                        return -1;
                    }

                    attribute.Value = selector.Substring(i + 1, close - i - 1);
                    i = close + 1;
                }
                else
                {
                    int valueStart = i;
                    i = ScanName(selector, i);
                    if (i == valueStart)
                    {
                        return -1;
                    }

                    attribute.Value = selector.Substring(valueStart, i - valueStart);
                }

                i = SkipWhitespace(selector, i);
            }

            return i < selector.Length && selector[i] == ']' ? i + 1 : -1;
        }

        // the selectors of a rule, split at the commas that are not in brackets or quotes
        private static List<string> SplitSelectors(string selectors)
        {
            List<string> result = new List<string>();
            int start = 0;
            char quote = '\0';
            int brackets = 0;
            for (int i = 0; i < selectors.Length; i++)
            {
                char c = selectors[i];
                if (quote != '\0')
                {
                    if (c == quote)
                    {
                        quote = '\0';
                    }
                }
                else if (c == '"' || c == '\'')
                {
                    quote = c;
                }
                else if (c == '[' || c == '(')
                {
                    brackets++;
                }
                else if (c == ']' || c == ')')
                {
                    brackets--;
                }
                else if (c == ',' && brackets == 0)
                {
                    result.Add(selectors.Substring(start, i - start).Trim());
                    start = i + 1;
                }
            }

            result.Add(selectors.Substring(start).Trim());
            return result;
        }

        private static bool IsNameStart(char c)
        {
            return char.IsLetter(c) || c == '_' || c == '-' || c > 127;
        }

        private static int ScanName(string text, int position)
        {
            while (position < text.Length && (char.IsLetterOrDigit(text[position]) || text[position] == '-' || text[position] == '_' || text[position] > 127))
            {
                position++;
            }

            return position;
        }

        private static List<CssDeclaration> ParseDeclarations(string text)
        {
            List<CssDeclaration> declarations = new List<CssDeclaration>();
            foreach (string part in RemoveComments(text).Split(';'))
            {
                int colon = part.IndexOf(':');
                if (colon <= 0)
                {
                    continue;
                }

                string name = part.Substring(0, colon).Trim().ToLowerInvariant();
                string value = part.Substring(colon + 1).Trim();
                // !important, also with space after the ! (CSS allows it)
                int important = value.LastIndexOf('!');
                if (important >= 0 && string.Equals(value.Substring(important + 1).Trim(), "important", StringComparison.OrdinalIgnoreCase))
                {
                    value = value.Substring(0, important).Trim();
                }
                else
                {
                    important = -1;
                }

                if (name.Length > 0 && value.Length > 0)
                {
                    declarations.Add(new CssDeclaration { Name = name, Value = value, Important = important >= 0 });
                }
            }

            return declarations;
        }

        private static string RemoveComments(string text)
        {
            int start = text.IndexOf("/*", StringComparison.Ordinal);
            if (start < 0)
            {
                return text;
            }

            StringBuilder builder = new StringBuilder();
            int position = 0;
            while (start >= 0)
            {
                builder.Append(text, position, start - position);
                int end = text.IndexOf("*/", start + 2, StringComparison.Ordinal);
                if (end < 0)
                {
                    return builder.ToString();
                }

                position = end + 2;
                start = text.IndexOf("/*", position, StringComparison.Ordinal);
            }

            builder.Append(text, position, text.Length - position);
            return builder.ToString();
        }

        internal static double[] ParseViewBox(string text)
        {
            List<double> numbers = ParseNumbers(text);
            if (numbers.Count != 4 || !(numbers[2] > 0) || !(numbers[3] > 0))
            {
                return null;
            }

            return numbers.ToArray();
        }

        // the transform that shows the view box in a viewport of the size (preserveAspectRatio: align and meet or slice)
        internal static double[] ViewBoxTransform(double[] viewBox, string preserveAspectRatio, double width, double height)
        {
            double scaleX = width / viewBox[2];
            double scaleY = height / viewBox[3];
            string align = "xMidYMid";
            bool slice = false;
            if (preserveAspectRatio != null)
            {
                string[] parts = preserveAspectRatio.Split(new[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);
                int first = parts.Length > 0 && parts[0] == "defer" ? 1 : 0;
                if (parts.Length > first)
                {
                    align = parts[first];
                }

                slice = parts.Length > first + 1 && parts[first + 1] == "slice";
            }

            double translateX = 0;
            double translateY = 0;
            if (align != "none")
            {
                double scale = slice ? Math.Max(scaleX, scaleY) : Math.Min(scaleX, scaleY);
                scaleX = scaleY = scale;
                double spareX = width - viewBox[2] * scale;
                double spareY = height - viewBox[3] * scale;
                if (align.IndexOf("xMid", StringComparison.Ordinal) >= 0)
                {
                    translateX = spareX / 2;
                }
                else if (align.IndexOf("xMax", StringComparison.Ordinal) >= 0)
                {
                    translateX = spareX;
                }

                if (align.IndexOf("YMid", StringComparison.Ordinal) >= 0)
                {
                    translateY = spareY / 2;
                }
                else if (align.IndexOf("YMax", StringComparison.Ordinal) >= 0)
                {
                    translateY = spareY;
                }
            }

            return new[] { scaleX, 0, 0, scaleY, translateX - viewBox[0] * scaleX, translateY - viewBox[1] * scaleY };
        }

        // matrix(), translate(), scale(), rotate(), skewX() and skewY(), applied from the last to the first; null for
        // none or for text that is not a transform list
        internal static double[] ParseTransform(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            double[] result = null;
            int position = 0;
            while (position < text.Length)
            {
                int open = text.IndexOf('(', position);
                if (open < 0)
                {
                    break;
                }

                int close = text.IndexOf(')', open);
                if (close < 0)
                {
                    return null;
                }

                string name = text.Substring(position, open - position).Trim().TrimStart(',').Trim();
                List<double> a = ParseNumbers(text.Substring(open + 1, close - open - 1));
                position = close + 1;
                double[] matrix;
                switch (name)
                {
                    case "matrix":
                        if (a.Count != 6)
                        {
                            return null;
                        }

                        matrix = a.ToArray();
                        break;
                    case "translate":
                        if (a.Count < 1)
                        {
                            return null;
                        }

                        matrix = Translate(a[0], a.Count > 1 ? a[1] : 0);
                        break;
                    case "scale":
                        if (a.Count < 1)
                        {
                            return null;
                        }

                        matrix = new[] { a[0], 0, 0, a.Count > 1 ? a[1] : a[0], 0, 0 };
                        break;
                    case "rotate":
                        if (a.Count < 1)
                        {
                            return null;
                        }

                        double angle = a[0] * Math.PI / 180;
                        double cos = Math.Cos(angle);
                        double sin = Math.Sin(angle);
                        matrix = new[] { cos, sin, -sin, cos, 0, 0 };
                        if (a.Count >= 3)
                        {
                            matrix = Multiply(Translate(a[1], a[2]), Multiply(matrix, Translate(-a[1], -a[2])));
                        }

                        break;
                    case "skewX":
                        if (a.Count < 1)
                        {
                            return null;
                        }

                        matrix = new[] { 1, 0, Math.Tan(a[0] * Math.PI / 180), 1, 0, 0 };
                        break;
                    case "skewY":
                        if (a.Count < 1)
                        {
                            return null;
                        }

                        matrix = new[] { 1, Math.Tan(a[0] * Math.PI / 180), 0, 1, 0, 0 };
                        break;
                    default:
                        return null;
                }

                result = result == null ? matrix : Multiply(result, matrix);
            }

            return result == null || IsIdentity(result) ? null : result;
        }

        internal static double[] Translate(double x, double y)
        {
            return new[] { 1, 0, 0, 1, x, y };
        }

        // the transform that applies the second and then the first
        internal static double[] Multiply(double[] first, double[] second)
        {
            return new[]
            {
                first[0] * second[0] + first[2] * second[1],
                first[1] * second[0] + first[3] * second[1],
                first[0] * second[2] + first[2] * second[3],
                first[1] * second[2] + first[3] * second[3],
                first[0] * second[4] + first[2] * second[5] + first[4],
                first[1] * second[4] + first[3] * second[5] + first[5]
            };
        }

        internal static bool IsIdentity(double[] m)
        {
            return m[0] == 1 && m[1] == 0 && m[2] == 0 && m[3] == 1 && m[4] == 0 && m[5] == 0;
        }

        private static bool TryParseOpacity(string text, out double opacity)
        {
            opacity = 1;
            if (text == null)
            {
                return false;
            }

            text = text.Trim();
            bool percent = text.EndsWith("%", StringComparison.Ordinal);
            if (!TryParseNumber(percent ? text.Substring(0, text.Length - 1) : text, out opacity))
            {
                opacity = 1;
                return false;
            }

            if (percent)
            {
                opacity /= 100;
            }

            opacity = Math.Max(0, Math.Min(1, opacity));
            return true;
        }

        private static bool TryParseNumber(string text, out double value)
        {
            value = 0;
            return text != null && double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private double Length(string text, double reference, double fallback)
        {
            double value;
            return TryParseLength(text, reference, out value) ? value : fallback;
        }

        // a length of the element being read (em and ex of its font size)
        private bool TryParseLength(string text, double reference, out double value)
        {
            return TryParseLength(text, reference, fontSize, out value);
        }

        // a length in user units (px): a number with an optional unit, a percentage of the reference; em is the font
        // size, ex half of it
        internal static bool TryParseLength(string text, double reference, double em, out double value)
        {
            value = 0;
            if (text == null)
            {
                return false;
            }

            text = text.Trim();
            int end = ScanNumber(text, 0);
            if (end == 0)
            {
                return false;
            }

            if (!double.TryParse(text.Substring(0, end), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                return false;
            }

            string unit = text.Substring(end).Trim().ToLowerInvariant();
            switch (unit)
            {
                case "":
                case "px":
                    break;
                case "pt":
                    value *= 4.0 / 3;
                    break;
                case "pc":
                    value *= 16;
                    break;
                case "mm":
                    value *= 96 / 25.4;
                    break;
                case "cm":
                    value *= 96 / 2.54;
                    break;
                case "in":
                    value *= 96;
                    break;
                case "em":
                    value *= em;
                    break;
                case "ex":
                    value *= em / 2;
                    break;
                case "%":
                    if (double.IsNaN(reference))
                    {
                        return false;
                    }

                    value = value * reference / 100;
                    break;
                default:
                    return false;
            }

            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        // the end of a number at the position (the position when there is none): sign, digits, point, digits and an
        // exponent only when digits follow it (so 2em is 2 and em)
        private static int ScanNumber(string text, int position)
        {
            int i = position;
            if (i < text.Length && (text[i] == '+' || text[i] == '-'))
            {
                i++;
            }

            int digits = 0;
            while (i < text.Length && char.IsDigit(text[i]))
            {
                i++;
                digits++;
            }

            if (i < text.Length && text[i] == '.')
            {
                int afterPoint = i + 1;
                int fraction = 0;
                while (afterPoint < text.Length && char.IsDigit(text[afterPoint]))
                {
                    afterPoint++;
                    fraction++;
                }

                if (fraction > 0 || digits > 0)
                {
                    i = afterPoint;
                    digits += fraction;
                }
            }

            if (digits == 0)
            {
                return position;
            }

            if (i < text.Length && (text[i] == 'e' || text[i] == 'E'))
            {
                int exponent = i + 1;
                if (exponent < text.Length && (text[exponent] == '+' || text[exponent] == '-'))
                {
                    exponent++;
                }

                if (exponent < text.Length && char.IsDigit(text[exponent]))
                {
                    while (exponent < text.Length && char.IsDigit(text[exponent]))
                    {
                        exponent++;
                    }

                    i = exponent;
                }
            }

            return i;
        }

        // numbers separated by whitespace or commas, or by nothing where a sign or a second point starts the next one
        internal static List<double> ParseNumbers(string text)
        {
            List<double> numbers = new List<double>();
            if (text == null)
            {
                return numbers;
            }

            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (char.IsWhiteSpace(c) || c == ',')
                {
                    i++;
                    continue;
                }

                int end = ScanNumber(text, i);
                if (end == i)
                {
                    break;
                }

                double value;
                if (!double.TryParse(text.Substring(i, end - i), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                {
                    break;
                }

                numbers.Add(value);
                i = end;
            }

            return numbers;
        }

        private static string CollapseWhitespace(string text)
        {
            StringBuilder builder = new StringBuilder(text.Length);
            bool space = false;
            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c))
                {
                    space = builder.Length > 0;
                    continue;
                }

                if (space)
                {
                    builder.Append(' ');
                    space = false;
                }

                builder.Append(c);
            }

            return builder.ToString();
        }

        // nine significant digits, so small and large values keep their precision (float has fewer)
        internal static string Number(double value)
        {
            return value.ToString("G9", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// The part of SVG path data up to its first error (SVG draws a path up to the error): whole commands with all
        /// their numbers, the radii of arcs without a sign (SVG takes their absolute value); empty when it does not
        /// start with a move or draws nothing. Like the SVG grammar: whitespace before a command, at most one comma
        /// between two numbers, numbers within the range of float.
        /// </summary>
        internal static string ValidPathData(string data)
        {
            List<int> signs = new List<int>();
            int position = 0;
            int validEnd = 0;
            bool first = true;
            bool drawn = false;
            while (true)
            {
                position = SkipWhitespace(data, position);
                if (position >= data.Length)
                {
                    break;
                }

                char command = data[position];
                int count = ParameterCount(command);
                if (count < 0 || (first && command != 'M' && command != 'm'))
                {
                    break;
                }

                first = false;
                position++;
                if (count == 0)
                {
                    validEnd = position;
                    continue;
                }

                // groups of parameters until the next command, a comma between two of them
                int groups = 0;
                bool error = false;
                while (true)
                {
                    int next = SkipWhitespace(data, position);
                    if (next >= data.Length || ParameterCount(data[next]) >= 0)
                    {
                        break;
                    }

                    if (groups > 0 && data[next] == ',')
                    {
                        next = SkipWhitespace(data, next + 1);
                    }

                    int end = ScanGroup(data, next, command, count, signs);
                    if (end < 0)
                    {
                        error = true;
                        break;
                    }

                    position = end;
                    validEnd = end;
                    groups++;
                    drawn |= groups > 1 || (command != 'M' && command != 'm');
                }

                if (error || groups == 0)
                {
                    break;
                }
            }

            if (!drawn)
            {
                return string.Empty;
            }

            // the sign of a radius becomes a space: it may be the only separator from the number before it
            StringBuilder result = new StringBuilder(validEnd);
            for (int i = 0; i < validEnd; i++)
            {
                result.Append(signs.Contains(i) ? ' ' : data[i]);
            }

            return result.ToString().Trim();
        }

        // the number of parameters of a command, 0 for close, -1 for a character that is not a command
        private static int ParameterCount(char command)
        {
            switch (char.ToUpperInvariant(command))
            {
                case 'Z':
                    return 0;
                case 'H':
                case 'V':
                    return 1;
                case 'M':
                case 'L':
                case 'T':
                    return 2;
                case 'S':
                case 'Q':
                    return 4;
                case 'C':
                    return 6;
                case 'A':
                    return 7;
                default:
                    return -1;
            }
        }

        // the end of one group of parameters of the command (from its first number), -1 when it is not complete; the
        // flags of an arc are single digits that need no separator, the minus signs of its radii are noted
        private static int ScanGroup(string data, int position, char command, int count, List<int> signs)
        {
            bool arc = command == 'A' || command == 'a';
            for (int i = 0; i < count; i++)
            {
                if (i > 0)
                {
                    position = SkipWhitespace(data, position);
                    if (position < data.Length && data[position] == ',')
                    {
                        position = SkipWhitespace(data, position + 1);
                    }
                }

                if (position >= data.Length)
                {
                    return -1;
                }

                if (arc && (i == 3 || i == 4))
                {
                    if (data[position] != '0' && data[position] != '1')
                    {
                        return -1;
                    }

                    position++;
                    continue;
                }

                int end = ScanNumber(data, position);
                double value;
                if (end == position || !double.TryParse(data.Substring(position, end - position), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                    || double.IsNaN(value) || Math.Abs(value) > float.MaxValue)
                {
                    return -1;
                }

                if (arc && i < 2 && data[position] == '-')
                {
                    signs.Add(position);
                }

                position = end;
            }

            return position;
        }

        private static int SkipWhitespace(string data, int position)
        {
            while (position < data.Length && char.IsWhiteSpace(data[position]))
            {
                position++;
            }

            return position;
        }

        private static string Pair(double x, double y)
        {
            return Number(x) + "," + Number(y);
        }
    }
}
