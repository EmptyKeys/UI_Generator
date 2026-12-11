using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Markup;
using System.Xml;
using EmptyKeys.UserInterface.Media.Svg;
using WpfDrawingGroup = System.Windows.Media.DrawingGroup;
using WpfGeometry = System.Windows.Media.Geometry;

namespace EmptyKeys.UserInterface.Generator
{
    /// <summary>
    /// Converts SVG documents to XAML: each becomes a DrawingImage in a ResourceDictionary, keyed by its file name. The
    /// dictionary is ordinary XAML: the generator turns it into code and the XAML loader of the library reads it.
    /// </summary>
    /// <remarks>
    /// The SVG documents are read like SvgImage of the library reads them (the same parser): shapes, groups, use,
    /// gradients, strokes, transforms and clip paths; text, images, masks, patterns, markers and filters are left out.
    /// </remarks>
    public static class SvgXamlWriter
    {
        private const string PresentationNamespace = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
        private const string XamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

        /// <summary>
        /// Converts the .svg files of the directory (and its subdirectories) into a resource dictionary file. A file
        /// that is not an SVG document is reported and left out.
        /// </summary>
        /// <param name="svgDirectory">The directory with the SVG files.</param>
        /// <param name="outputFile">The XAML file to write.</param>
        /// <param name="log">Where errors are reported.</param>
        /// <returns>The number of images written.</returns>
        public static int WriteResourceDictionary(string svgDirectory, string outputFile, TextWriter log)
        {
            List<KeyValuePair<string, Func<SvgDocument>>> documents = new List<KeyValuePair<string, Func<SvgDocument>>>();
            string root = Path.GetFullPath(svgDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            List<string> files = new List<string>(Directory.EnumerateFiles(svgDirectory, "*.svg", SearchOption.AllDirectories));
            files.Sort(StringComparer.OrdinalIgnoreCase);
            foreach (string file in files)
            {
                string relative = Path.GetFullPath(file).Substring(root.Length);
                string key = Path.ChangeExtension(relative, null).Replace(Path.DirectorySeparatorChar, '/');

                // read as bytes, so the encoding of the XML declaration applies (like SvgImage.Load)
                string path = file;
                documents.Add(new KeyValuePair<string, Func<SvgDocument>>(key, () =>
                {
                    using (Stream stream = File.OpenRead(path))
                    {
                        return SvgParser.Parse(stream);
                    }
                }));
            }

            int count;
            string xaml = WriteDocuments(documents, log, out count);
            string directory = Path.GetDirectoryName(Path.GetFullPath(outputFile));
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(outputFile, xaml, new UTF8Encoding(true));
            return count;
        }

        /// <summary>
        /// Converts SVG documents (key and text) into the XAML of a resource dictionary of DrawingImages.
        /// </summary>
        /// <param name="documents">The keys and the texts of the documents.</param>
        /// <param name="log">Where errors are reported, null for nowhere.</param>
        /// <param name="count">The number of images written.</param>
        /// <returns>The XAML.</returns>
        public static string ConvertToResourceDictionary(IEnumerable<KeyValuePair<string, string>> documents, TextWriter log, out int count)
        {
            List<KeyValuePair<string, Func<SvgDocument>>> parsers = new List<KeyValuePair<string, Func<SvgDocument>>>();
            foreach (KeyValuePair<string, string> document in documents)
            {
                string svg = document.Value;
                parsers.Add(new KeyValuePair<string, Func<SvgDocument>>(document.Key, () =>
                {
                    using (StringReader reader = new StringReader(svg))
                    {
                        return SvgParser.Parse(reader);
                    }
                }));
            }

            return WriteDocuments(parsers, log, out count);
        }

        private static string WriteDocuments(IEnumerable<KeyValuePair<string, Func<SvgDocument>>> documents, TextWriter log, out int count)
        {
            count = 0;
            StringBuilder text = new StringBuilder();
            using (XmlWriter writer = XmlWriter.Create(text, Settings(false)))
            {
                writer.WriteStartElement("ResourceDictionary", PresentationNamespace);
                writer.WriteAttributeString("xmlns", "x", null, XamlNamespace);
                foreach (KeyValuePair<string, Func<SvgDocument>> document in documents)
                {
                    SvgDocument svg;
                    try
                    {
                        svg = document.Value();

                        // written once on the side: a document that cannot be written is left out whole, it does
                        // not leave half an image in the dictionary
                        using (XmlWriter trial = XmlWriter.Create(new StringBuilder(), Settings(true)))
                        {
                            WriteDrawingImage(trial, svg, document.Key);
                        }
                    }
                    catch (Exception e)
                    {
                        // any error (a file that cannot be read, a value WPF does not take) costs only this image
                        if (log != null)
                        {
                            log.WriteLine("ERROR: " + document.Key + ".svg: " + e.Message);
                        }

                        continue;
                    }

                    WriteDrawingImage(writer, svg, document.Key);
                    count++;
                }

                writer.WriteEndElement();
            }

            return text.ToString();
        }

        /// <summary>
        /// Converts one SVG document into the XAML of a DrawingImage (with the namespace declarations).
        /// </summary>
        /// <param name="svg">The text of the document.</param>
        /// <returns>The XAML.</returns>
        /// <exception cref="FormatException">The text is not an SVG document.</exception>
        public static string ConvertToDrawingImage(string svg)
        {
            SvgDocument document;
            using (StringReader reader = new StringReader(svg))
            {
                document = SvgParser.Parse(reader);
            }

            StringBuilder text = new StringBuilder();
            using (XmlWriter writer = XmlWriter.Create(text, Settings(false)))
            {
                WriteDrawingImage(writer, document, null);
            }

            return text.ToString();
        }

        private static XmlWriterSettings Settings(bool fragment)
        {
            return new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "    ",
                OmitXmlDeclaration = true,
                ConformanceLevel = fragment ? ConformanceLevel.Fragment : ConformanceLevel.Document
            };
        }

        private static void WriteDrawingImage(XmlWriter writer, SvgDocument document, string key)
        {
            writer.WriteStartElement("DrawingImage", PresentationNamespace);
            if (key != null)
            {
                writer.WriteAttributeString("Key", XamlNamespace, key);
            }

            writer.WriteStartElement("DrawingImage.Drawing", PresentationNamespace);
            bool hasSize = !double.IsNaN(document.Width) && !double.IsNaN(document.Height);
            if (hasSize)
            {
                // the image keeps the size of the document: an invisible rectangle of that size, and what is drawn
                // outside of it is clipped
                string rect = "0,0," + SvgParser.Number(document.Width) + "," + SvgParser.Number(document.Height);
                writer.WriteStartElement("DrawingGroup", PresentationNamespace);
                if (ExceedsViewport(document))
                {
                    writer.WriteStartElement("DrawingGroup.ClipGeometry", PresentationNamespace);
                    writer.WriteStartElement("RectangleGeometry", PresentationNamespace);
                    writer.WriteAttributeString("Rect", rect);
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                }

                writer.WriteStartElement("GeometryDrawing", PresentationNamespace);
                writer.WriteAttributeString("Brush", "#00000000");
                writer.WriteStartElement("GeometryDrawing.Geometry", PresentationNamespace);
                writer.WriteStartElement("RectangleGeometry", PresentationNamespace);
                writer.WriteAttributeString("Rect", rect);
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            if (HasContent(document.Root))
            {
                WriteNode(writer, document.Root);
            }
            else if (!hasSize)
            {
                writer.WriteStartElement("DrawingGroup", PresentationNamespace);
                writer.WriteEndElement();
            }

            if (hasSize)
            {
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        // whether the drawing reaches outside the size of the document (it is then clipped): the bounds WPF gives
        private static bool ExceedsViewport(SvgDocument document)
        {
            if (!HasContent(document.Root))
            {
                return false;
            }

            StringBuilder text = new StringBuilder();
            using (XmlWriter writer = XmlWriter.Create(text, Settings(true)))
            {
                WriteNode(writer, document.Root);
            }

            WpfDrawingGroup content = (WpfDrawingGroup)XamlReader.Parse(text.ToString());
            System.Windows.Rect bounds = content.Bounds;
            return !bounds.IsEmpty && document.Exceeds(bounds.X, bounds.Y, bounds.Right, bounds.Bottom);
        }

        private static bool HasContent(SvgNode node)
        {
            if (node.Clip != null && node.Clip.Shapes.Count == 0)
            {
                return false;
            }

            SvgGroup group = node as SvgGroup;
            if (group == null)
            {
                return IsValid(((SvgShape)node).PathData);
            }

            foreach (SvgNode child in group.Children)
            {
                if (HasContent(child))
                {
                    return true;
                }
            }

            return false;
        }

        // path data WPF reads (the library leaves out a shape whose data it cannot read too)
        private static bool IsValid(string data)
        {
            try
            {
                WpfGeometry.Parse(data);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                // values the parser of the library reads and WPF does not (the parser keeps data both read)
                return false;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        private static void WriteNode(XmlWriter writer, SvgNode node)
        {
            SvgShape shape = node as SvgShape;
            bool needsGroup = shape == null || node.Transform != null || node.Opacity < 1 || node.Clip != null;
            if (needsGroup)
            {
                writer.WriteStartElement("DrawingGroup", PresentationNamespace);
                if (node.Opacity < 1)
                {
                    writer.WriteAttributeString("Opacity", SvgParser.Number(node.Opacity));
                }

                if (node.Transform != null)
                {
                    writer.WriteStartElement("DrawingGroup.Transform", PresentationNamespace);
                    WriteMatrixTransform(writer, node.Transform);
                    writer.WriteEndElement();
                }

                if (node.Clip != null)
                {
                    writer.WriteStartElement("DrawingGroup.ClipGeometry", PresentationNamespace);
                    WriteClip(writer, node.Clip.Shapes, 0);
                    writer.WriteEndElement();
                }
            }

            if (shape != null)
            {
                WriteShape(writer, shape);
            }
            else
            {
                foreach (SvgNode child in ((SvgGroup)node).Children)
                {
                    if (HasContent(child))
                    {
                        WriteNode(writer, child);
                    }
                }
            }

            if (needsGroup)
            {
                writer.WriteEndElement();
            }
        }

        private static void WriteMatrixTransform(XmlWriter writer, double[] m)
        {
            writer.WriteStartElement("MatrixTransform", PresentationNamespace);
            writer.WriteAttributeString("Matrix", string.Join(",", Array.ConvertAll(m, SvgParser.Number)));
            writer.WriteEndElement();
        }

        // the union of the shapes from the index on
        private static void WriteClip(XmlWriter writer, List<SvgShape> shapes, int index)
        {
            while (index + 1 < shapes.Count && !IsValid(shapes[index].PathData))
            {
                index++;
            }

            if (index + 1 >= shapes.Count)
            {
                WriteClipShape(writer, shapes[index]);
                return;
            }

            writer.WriteStartElement("CombinedGeometry", PresentationNamespace);
            writer.WriteStartElement("CombinedGeometry.Geometry1", PresentationNamespace);
            WriteClipShape(writer, shapes[index]);
            writer.WriteEndElement();
            writer.WriteStartElement("CombinedGeometry.Geometry2", PresentationNamespace);
            WriteClip(writer, shapes, index + 1);
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private static void WriteClipShape(XmlWriter writer, SvgShape shape)
        {
            writer.WriteStartElement("PathGeometry", PresentationNamespace);
            writer.WriteAttributeString("FillRule", shape.EvenOdd ? "EvenOdd" : "Nonzero");
            if (IsValid(shape.PathData))
            {
                writer.WriteAttributeString("Figures", shape.PathData);
            }

            if (shape.Transform != null)
            {
                writer.WriteStartElement("PathGeometry.Transform", PresentationNamespace);
                WriteMatrixTransform(writer, shape.Transform);
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
        }

        private static void WriteShape(XmlWriter writer, SvgShape shape)
        {
            writer.WriteStartElement("GeometryDrawing", PresentationNamespace);
            writer.WriteAttributeString("Geometry", (shape.EvenOdd ? "F0 " : "F1 ") + shape.PathData);
            if (shape.Fill != null && shape.Fill.Gradient == null)
            {
                writer.WriteAttributeString("Brush", Color(shape.Fill.Color));
            }

            if (shape.Fill != null && shape.Fill.Gradient != null)
            {
                writer.WriteStartElement("GeometryDrawing.Brush", PresentationNamespace);
                WriteGradient(writer, shape.Fill.Gradient);
                writer.WriteEndElement();
            }

            if (shape.Stroke != null)
            {
                writer.WriteStartElement("GeometryDrawing.Pen", PresentationNamespace);
                WritePen(writer, shape);
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
        }

        private static void WritePen(XmlWriter writer, SvgShape shape)
        {
            writer.WriteStartElement("Pen", PresentationNamespace);
            if (shape.Stroke.Gradient == null)
            {
                writer.WriteAttributeString("Brush", Color(shape.Stroke.Color));
            }

            writer.WriteAttributeString("Thickness", SvgParser.Number(shape.StrokeWidth));
            string cap = shape.LineCap == "round" ? "Round" : shape.LineCap == "square" ? "Square" : "Flat";
            if (cap != "Flat")
            {
                writer.WriteAttributeString("StartLineCap", cap);
                writer.WriteAttributeString("EndLineCap", cap);
            }

            if (shape.LineJoin == "round")
            {
                writer.WriteAttributeString("LineJoin", "Round");
            }
            else if (shape.LineJoin == "bevel")
            {
                writer.WriteAttributeString("LineJoin", "Bevel");
            }
            else
            {
                writer.WriteAttributeString("MiterLimit", SvgParser.Number(shape.MiterLimit));
            }

            if (shape.Dashes != null)
            {
                // the dashes of a pen are in thicknesses; they end with the line cap
                writer.WriteAttributeString("DashCap", cap);
                string[] dashes = new string[shape.Dashes.Length];
                for (int i = 0; i < dashes.Length; i++)
                {
                    dashes[i] = SvgParser.Number(shape.Dashes[i] / shape.StrokeWidth);
                }

                writer.WriteStartElement("Pen.DashStyle", PresentationNamespace);
                writer.WriteStartElement("DashStyle", PresentationNamespace);
                writer.WriteAttributeString("Dashes", string.Join(" ", dashes));
                if (shape.DashOffset != 0)
                {
                    writer.WriteAttributeString("Offset", SvgParser.Number(shape.DashOffset / shape.StrokeWidth));
                }

                writer.WriteEndElement();
                writer.WriteEndElement();
            }

            if (shape.Stroke.Gradient != null)
            {
                writer.WriteStartElement("Pen.Brush", PresentationNamespace);
                WriteGradient(writer, shape.Stroke.Gradient);
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
        }

        private static void WriteGradient(XmlWriter writer, SvgGradient gradient)
        {
            if (gradient.IsRadial)
            {
                writer.WriteStartElement("RadialGradientBrush", PresentationNamespace);
                writer.WriteAttributeString("Center", Point(gradient.CX, gradient.CY));
                writer.WriteAttributeString("GradientOrigin", Point(gradient.FX, gradient.FY));
                writer.WriteAttributeString("RadiusX", SvgParser.Number(gradient.RX));
                writer.WriteAttributeString("RadiusY", SvgParser.Number(gradient.RY));
            }
            else
            {
                writer.WriteStartElement("LinearGradientBrush", PresentationNamespace);
                writer.WriteAttributeString("StartPoint", Point(gradient.X1, gradient.Y1));
                writer.WriteAttributeString("EndPoint", Point(gradient.X2, gradient.Y2));
            }

            if (gradient.UserSpaceUnits)
            {
                writer.WriteAttributeString("MappingMode", "Absolute");
            }

            if (gradient.Spread == "reflect")
            {
                writer.WriteAttributeString("SpreadMethod", "Reflect");
            }
            else if (gradient.Spread == "repeat")
            {
                writer.WriteAttributeString("SpreadMethod", "Repeat");
            }

            foreach (SvgGradientStop stop in gradient.Stops)
            {
                writer.WriteStartElement("GradientStop", PresentationNamespace);
                writer.WriteAttributeString("Color", Color(stop.Color));
                writer.WriteAttributeString("Offset", SvgParser.Number(stop.Offset));
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
        }

        private static string Point(double x, double y)
        {
            return SvgParser.Number(x) + "," + SvgParser.Number(y);
        }

        private static string Color(SvgColor color)
        {
            return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}{3:X2}", color.A, color.R, color.G, color.B);
        }
    }
}
