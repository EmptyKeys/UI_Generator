using System.Collections.Generic;

namespace EmptyKeys.UserInterface.Media.Svg
{
    // The drawing an SVG document describes, with its styles, references and units resolved: groups and shapes with
    // their transforms (a, b, c, d, e, f: x' = a x + c y + e, y' = b x + d y + f), opacities, clips, fills and strokes.
    // Only base class library types, so the generator can use it too (it links these files).

    /// <summary>
    /// A color with straight (not premultiplied) alpha.
    /// </summary>
    internal struct SvgColor
    {
        public byte R;
        public byte G;
        public byte B;
        public byte A;

        public SvgColor(byte r, byte g, byte b, byte a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }
    }

    internal sealed class SvgGradientStop
    {
        public double Offset;
        public SvgColor Color;
    }

    /// <summary>
    /// A linear or radial gradient. With bounding box units the coordinates are fractions of the bounds of the shape,
    /// otherwise they are in the units of the shape.
    /// </summary>
    internal sealed class SvgGradient
    {
        public bool IsRadial;
        public bool UserSpaceUnits;

        // linear
        public double X1;
        public double Y1;
        public double X2;
        public double Y2;

        // radial: the ellipse and the focus
        public double CX;
        public double CY;
        public double RX;
        public double RY;
        public double FX;
        public double FY;

        // pad, reflect or repeat
        public string Spread = "pad";

        public List<SvgGradientStop> Stops = new List<SvgGradientStop>();
    }

    /// <summary>
    /// A fill or a stroke: a color or a gradient, with the opacity of the paint in the colors.
    /// </summary>
    internal sealed class SvgPaint
    {
        public SvgColor Color;
        public SvgGradient Gradient;
    }

    internal abstract class SvgNode
    {
        // null for none
        public double[] Transform;
        public double Opacity = 1;

        // null for none; a clip without shapes hides the node
        public SvgClip Clip;
    }

    internal sealed class SvgGroup : SvgNode
    {
        public readonly List<SvgNode> Children = new List<SvgNode>();
    }

    /// <summary>
    /// A shape: its outline as path markup in its own units, how it is filled and stroked.
    /// </summary>
    internal sealed class SvgShape : SvgNode
    {
        public string PathData;
        public bool EvenOdd;

        // null for none
        public SvgPaint Fill;
        public SvgPaint Stroke;

        public double StrokeWidth = 1;

        // butt, round or square
        public string LineCap = "butt";

        // miter, round or bevel
        public string LineJoin = "miter";
        public double MiterLimit = 4;

        // in units, null for a solid stroke
        public double[] Dashes;
        public double DashOffset;
    }

    /// <summary>
    /// The area a node is clipped to: the union of the shapes (each with its transform and clip rule), in the units of
    /// the node.
    /// </summary>
    internal sealed class SvgClip
    {
        public readonly List<SvgShape> Shapes = new List<SvgShape>();
    }

    internal sealed class SvgDocument
    {
        // the size of the image, NaN when the document gives none
        public double Width = double.NaN;
        public double Height = double.NaN;

        // the root group, with the transform from the view box to the size
        public SvgGroup Root;

        /// <summary>
        /// Whether a drawing with the bounds reaches outside the size by more than rounding (it is then clipped).
        /// </summary>
        public bool Exceeds(double left, double top, double right, double bottom)
        {
            const double Slack = 0.01;
            return left < -Slack || top < -Slack || right > Width + Slack || bottom > Height + Slack;
        }
    }
}
