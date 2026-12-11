using System;
using System.CodeDom;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Implements value generator for DrawingImage: its drawing tree of DrawingGroups and GeometryDrawings with their
    /// brushes, pens, geometries, transforms and clips.
    /// </summary>
    public class DrawingImageGeneratorValue : IGeneratorValue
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
                return typeof(DrawingImage);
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
            DrawingImage image = value as DrawingImage;
            if (image == null)
            {
                return null;
            }

            method.Statements.Add(new CodeVariableDeclarationStatement("DrawingImage", baseName, new CodeObjectCreateExpression("DrawingImage")));
            CodeExpression valueExpression = new CodeVariableReferenceExpression(baseName);
            if (image.Drawing != null)
            {
                CodeExpression drawing = GenerateDrawing(parentClass, method, image.Drawing, baseName + "_d", dictionary);
                if (drawing != null)
                {
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(valueExpression, "Drawing"), drawing));
                }
            }

            if (image.IsFrozen)
            {
                method.Statements.Add(new CodeMethodInvokeExpression(valueExpression, "Freeze"));
            }

            return valueExpression;
        }

        private static CodeExpression GenerateDrawing(CodeTypeDeclaration parentClass, CodeMemberMethod method, Drawing drawing, string name, ResourceDictionary dictionary)
        {
            DrawingGroup group = drawing as DrawingGroup;
            if (group != null)
            {
                method.Statements.Add(new CodeVariableDeclarationStatement("DrawingGroup", name, new CodeObjectCreateExpression("DrawingGroup")));
                CodeExpression groupExpression = new CodeVariableReferenceExpression(name);
                CodeComHelper.GenerateFieldDoubleToFloat(method, groupExpression, group, DrawingGroup.OpacityProperty);
                if (group.Transform != null && !group.Transform.Value.IsIdentity)
                {
                    CodeExpression transform = new ValueGenerator().ProcessGenerators(parentClass, method, group.Transform, name + "_transform", dictionary);
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(groupExpression, "Transform"), transform));
                }

                if (group.ClipGeometry != null)
                {
                    CodeExpression clip = new ValueGenerator().ProcessGenerators(parentClass, method, group.ClipGeometry, name + "_clip", dictionary);
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(groupExpression, "ClipGeometry"), clip));
                }

                for (int i = 0; i < group.Children.Count; i++)
                {
                    CodeExpression child = GenerateDrawing(parentClass, method, group.Children[i], name + "_" + i, dictionary);
                    if (child != null)
                    {
                        method.Statements.Add(new CodeMethodInvokeExpression(new CodeFieldReferenceExpression(groupExpression, "Children"), "Add", child));
                    }
                }

                return groupExpression;
            }

            GeometryDrawing geometryDrawing = drawing as GeometryDrawing;
            if (geometryDrawing == null)
            {
                CodeComHelper.GenerateError(method, string.Format("Drawing {0} not supported", drawing.GetType().Name));
                return null;
            }

            method.Statements.Add(new CodeVariableDeclarationStatement("GeometryDrawing", name, new CodeObjectCreateExpression("GeometryDrawing")));
            CodeExpression drawingExpression = new CodeVariableReferenceExpression(name);
            if (geometryDrawing.Brush != null)
            {
                CodeExpression brush = CodeComHelper.GenerateBrushInstance(method, geometryDrawing.Brush, name + "_brush");
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(drawingExpression, "Brush"), brush));
            }

            if (geometryDrawing.Pen != null)
            {
                CodeExpression pen = GeneratePen(method, geometryDrawing.Pen, name + "_pen");
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(drawingExpression, "Pen"), pen));
            }

            if (geometryDrawing.Geometry != null)
            {
                CodeExpression geometry = new ValueGenerator().ProcessGenerators(parentClass, method, geometryDrawing.Geometry, name + "_geometry", dictionary);
                if (geometry != null)
                {
                    method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(drawingExpression, "Geometry"), geometry));
                }
            }

            return drawingExpression;
        }

        private static CodeExpression GeneratePen(CodeMemberMethod method, Pen pen, string name)
        {
            method.Statements.Add(new CodeVariableDeclarationStatement("Pen", name, new CodeObjectCreateExpression("Pen")));
            CodeExpression penExpression = new CodeVariableReferenceExpression(name);
            if (pen.Brush != null)
            {
                CodeExpression brush = CodeComHelper.GenerateBrushInstance(method, pen.Brush, name + "_brush");
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(penExpression, "Brush"), brush));
            }

            CodeComHelper.GenerateFieldDoubleToFloat(method, penExpression, pen, Pen.ThicknessProperty);
            CodeComHelper.GenerateFieldDoubleToFloat(method, penExpression, pen, Pen.MiterLimitProperty);
            CodeComHelper.GenerateEnumField<PenLineJoin>(method, penExpression, pen, Pen.LineJoinProperty);
            CodeComHelper.GenerateEnumField<PenLineCap>(method, penExpression, pen, Pen.StartLineCapProperty);
            CodeComHelper.GenerateEnumField<PenLineCap>(method, penExpression, pen, Pen.EndLineCapProperty);
            CodeComHelper.GenerateEnumField<PenLineCap>(method, penExpression, pen, Pen.DashCapProperty);
            DashStyle dashStyle = pen.DashStyle;
            if (dashStyle != null && dashStyle.Dashes != null && dashStyle.Dashes.Count > 0)
            {
                CodeExpression[] dashes = dashStyle.Dashes.Select(d => (CodeExpression)new CodePrimitiveExpression((float)d)).ToArray();
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(penExpression, "DashStyle"),
                    new CodeObjectCreateExpression("DashStyle", new CodeArrayCreateExpression("System.Single", dashes), new CodePrimitiveExpression((float)dashStyle.Offset))));
            }

            return penExpression;
        }
    }
}
