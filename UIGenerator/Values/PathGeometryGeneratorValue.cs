using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements value generator for StreamGeometry (Path Data written as a string) and PathGeometry. A StreamGeometry
    /// becomes calls of a StreamGeometryContext, nothing is parsed at run time; a PathGeometry becomes its figures and
    /// segments, with their bindings.
    /// </summary>
    public class PathGeometryGeneratorValue : IGeneratorValue
    {
        private readonly Type valueType;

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
                return valueType;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PathGeometryGeneratorValue"/> class.
        /// </summary>
        /// <param name="valueType">StreamGeometry or PathGeometry.</param>
        public PathGeometryGeneratorValue(Type valueType)
        {
            this.valueType = valueType;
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
            PathGeometry path = value as PathGeometry;
            if (path != null)
            {
                return GeneratePathGeometry(parentClass, method, path, baseName, dictionary);
            }

            Geometry geometry = value as Geometry;
            if (geometry == null)
            {
                return null;
            }

            return GenerateStreamGeometry(parentClass, method, geometry, baseName, dictionary);
        }

        private static CodeExpression Point(Point point)
        {
            return new CodeObjectCreateExpression("PointF", new CodePrimitiveExpression((float)point.X), new CodePrimitiveExpression((float)point.Y));
        }

        private static CodeExpression Points(IEnumerable<Point> points)
        {
            return new CodeArrayCreateExpression("PointF", points.Select(Point).ToArray());
        }

        // the figures of the geometry without its transform, which is generated as the Transform of the geometry
        private static PathGeometry GetFigures(Geometry geometry)
        {
            if (geometry.Transform != null && !geometry.Transform.Value.IsIdentity)
            {
                geometry = geometry.CloneCurrentValue();
                geometry.Transform = Transform.Identity;
            }

            return PathGeometry.CreateFromGeometry(geometry);
        }

        private static CodeExpression GenerateStreamGeometry(CodeTypeDeclaration parentClass, CodeMemberMethod method, Geometry geometry, string baseName, ResourceDictionary dictionary)
        {
            PathGeometry path = GetFigures(geometry);
            method.Statements.Add(new CodeVariableDeclarationStatement("StreamGeometry", baseName, new CodeObjectCreateExpression("StreamGeometry")));
            CodeExpression valueExpression = new CodeVariableReferenceExpression(baseName);
            if (path.FillRule != FillRule.EvenOdd)
            {
                CodeComHelper.GenerateEnumField(method, valueExpression, "FillRule", "FillRule", path.FillRule.ToString());
            }

            string contextName = baseName + "_ctx";
            method.Statements.Add(new CodeVariableDeclarationStatement("StreamGeometryContext", contextName, new CodeMethodInvokeExpression(valueExpression, "Open")));
            CodeExpression context = new CodeVariableReferenceExpression(contextName);
            foreach (PathFigure figure in path.Figures)
            {
                method.Statements.Add(new CodeMethodInvokeExpression(context, "BeginFigure",
                    Point(figure.StartPoint), new CodePrimitiveExpression(figure.IsFilled), new CodePrimitiveExpression(figure.IsClosed)));
                foreach (PathSegment segment in figure.Segments)
                {
                    CodeExpression call = GenerateContextCall(context, segment);
                    if (call == null)
                    {
                        CodeComHelper.GenerateError(method, string.Format("Path segment {0} not supported", segment.GetType().Name));
                        continue;
                    }

                    method.Statements.Add(call);
                }
            }

            method.Statements.Add(new CodeMethodInvokeExpression(context, "Close"));
            GeometryGeneratorHelper.GenerateTransform(parentClass, method, valueExpression, geometry, baseName, dictionary);
            if (geometry.IsFrozen)
            {
                method.Statements.Add(new CodeMethodInvokeExpression(valueExpression, "Freeze"));
            }

            return valueExpression;
        }

        private static CodeExpression GenerateContextCall(CodeExpression context, PathSegment segment)
        {
            CodeExpression stroked = new CodePrimitiveExpression(segment.IsStroked);
            CodeExpression smooth = new CodePrimitiveExpression(segment.IsSmoothJoin);
            LineSegment line = segment as LineSegment;
            if (line != null)
            {
                return new CodeMethodInvokeExpression(context, "LineTo", Point(line.Point), stroked, smooth);
            }

            PolyLineSegment polyLine = segment as PolyLineSegment;
            if (polyLine != null)
            {
                return new CodeMethodInvokeExpression(context, "PolyLineTo", Points(polyLine.Points), stroked, smooth);
            }

            BezierSegment bezier = segment as BezierSegment;
            if (bezier != null)
            {
                return new CodeMethodInvokeExpression(context, "BezierTo", Point(bezier.Point1), Point(bezier.Point2), Point(bezier.Point3), stroked, smooth);
            }

            PolyBezierSegment polyBezier = segment as PolyBezierSegment;
            if (polyBezier != null)
            {
                return new CodeMethodInvokeExpression(context, "PolyBezierTo", Points(polyBezier.Points), stroked, smooth);
            }

            QuadraticBezierSegment quadratic = segment as QuadraticBezierSegment;
            if (quadratic != null)
            {
                return new CodeMethodInvokeExpression(context, "QuadraticBezierTo", Point(quadratic.Point1), Point(quadratic.Point2), stroked, smooth);
            }

            PolyQuadraticBezierSegment polyQuadratic = segment as PolyQuadraticBezierSegment;
            if (polyQuadratic != null)
            {
                return new CodeMethodInvokeExpression(context, "PolyQuadraticBezierTo", Points(polyQuadratic.Points), stroked, smooth);
            }

            ArcSegment arc = segment as ArcSegment;
            if (arc != null)
            {
                return new CodeMethodInvokeExpression(context, "ArcTo", Point(arc.Point),
                    new CodeObjectCreateExpression("Size", new CodePrimitiveExpression((float)arc.Size.Width), new CodePrimitiveExpression((float)arc.Size.Height)),
                    new CodePrimitiveExpression((float)arc.RotationAngle), new CodePrimitiveExpression(arc.IsLargeArc),
                    new CodeFieldReferenceExpression(new CodeTypeReferenceExpression("SweepDirection"), arc.SweepDirection.ToString()), stroked, smooth);
            }

            return null;
        }

        private static CodeExpression GeneratePathGeometry(CodeTypeDeclaration parentClass, CodeMemberMethod method, PathGeometry path, string baseName, ResourceDictionary dictionary)
        {
            method.Statements.Add(new CodeVariableDeclarationStatement("PathGeometry", baseName, new CodeObjectCreateExpression("PathGeometry")));
            CodeExpression valueExpression = new CodeVariableReferenceExpression(baseName);
            CodeComHelper.GenerateEnumField<FillRule>(method, valueExpression, path, PathGeometry.FillRuleProperty);
            CodeComHelper.GenerateBindings(method, valueExpression, path, baseName);
            for (int f = 0; f < path.Figures.Count; f++)
            {
                PathFigure figure = path.Figures[f];
                string figureName = baseName + "_f" + f;
                method.Statements.Add(new CodeVariableDeclarationStatement("PathFigure", figureName, new CodeObjectCreateExpression("PathFigure")));
                CodeExpression figureExpression = new CodeVariableReferenceExpression(figureName);
                CodeComHelper.GeneratePointField(method, figureExpression, figure, PathFigure.StartPointProperty);
                CodeComHelper.GenerateField<bool>(method, figureExpression, figure, PathFigure.IsClosedProperty);
                CodeComHelper.GenerateField<bool>(method, figureExpression, figure, PathFigure.IsFilledProperty);
                CodeComHelper.GenerateBindings(method, figureExpression, figure, figureName);
                for (int s = 0; s < figure.Segments.Count; s++)
                {
                    string segmentName = figureName + "_s" + s;
                    CodeExpression segment = GenerateSegment(method, figure.Segments[s], segmentName);
                    if (segment != null)
                    {
                        method.Statements.Add(new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(figureExpression, "Segments"), "Add", segment));
                    }
                }

                method.Statements.Add(new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(valueExpression, "Figures"), "Add", figureExpression));
            }

            GeometryGeneratorHelper.GenerateTransform(parentClass, method, valueExpression, path, baseName, dictionary);
            return valueExpression;
        }

        private static CodeExpression GenerateSegment(CodeMemberMethod method, PathSegment segment, string name)
        {
            string typeName = segment.GetType().Name;
            if (!(segment is LineSegment || segment is PolyLineSegment || segment is BezierSegment || segment is PolyBezierSegment
                || segment is QuadraticBezierSegment || segment is PolyQuadraticBezierSegment || segment is ArcSegment))
            {
                CodeComHelper.GenerateError(method, string.Format("Path segment {0} not supported", typeName));
                return null;
            }

            method.Statements.Add(new CodeVariableDeclarationStatement(typeName, name, new CodeObjectCreateExpression(typeName)));
            CodeExpression target = new CodeVariableReferenceExpression(name);
            CodeComHelper.GenerateField<bool>(method, target, segment, PathSegment.IsStrokedProperty);
            CodeComHelper.GenerateField<bool>(method, target, segment, PathSegment.IsSmoothJoinProperty);
            if (segment is LineSegment)
            {
                CodeComHelper.GeneratePointField(method, target, segment, LineSegment.PointProperty);
            }
            else if (segment is BezierSegment)
            {
                CodeComHelper.GeneratePointField(method, target, segment, BezierSegment.Point1Property);
                CodeComHelper.GeneratePointField(method, target, segment, BezierSegment.Point2Property);
                CodeComHelper.GeneratePointField(method, target, segment, BezierSegment.Point3Property);
            }
            else if (segment is QuadraticBezierSegment)
            {
                CodeComHelper.GeneratePointField(method, target, segment, QuadraticBezierSegment.Point1Property);
                CodeComHelper.GeneratePointField(method, target, segment, QuadraticBezierSegment.Point2Property);
            }
            else if (segment is ArcSegment)
            {
                ArcSegment arc = (ArcSegment)segment;
                CodeComHelper.GeneratePointField(method, target, segment, ArcSegment.PointProperty);
                if (CodeComHelper.IsValidForFieldGenerator(segment.ReadLocalValue(ArcSegment.SizeProperty)))
                {
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, "Size"),
                        new CodeObjectCreateExpression("Size", new CodePrimitiveExpression((float)arc.Size.Width), new CodePrimitiveExpression((float)arc.Size.Height))));
                }

                CodeComHelper.GenerateFieldDoubleToFloat(method, target, segment, ArcSegment.RotationAngleProperty);
                CodeComHelper.GenerateField<bool>(method, target, segment, ArcSegment.IsLargeArcProperty);
                CodeComHelper.GenerateEnumField<SweepDirection>(method, target, segment, ArcSegment.SweepDirectionProperty);
            }
            else
            {
                DependencyProperty pointsProperty = segment is PolyLineSegment ? PolyLineSegment.PointsProperty
                    : segment is PolyBezierSegment ? PolyBezierSegment.PointsProperty : PolyQuadraticBezierSegment.PointsProperty;
                if (CodeComHelper.IsValidForFieldGenerator(segment.ReadLocalValue(pointsProperty)))
                {
                    PointCollection points = (PointCollection)segment.GetValue(pointsProperty);
                    method.Statements.Add(new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(target, "Points"), "AddRange", Points(points)));
                }
            }

            CodeComHelper.GenerateBindings(method, target, segment, name);
            return target;
        }
    }
}
