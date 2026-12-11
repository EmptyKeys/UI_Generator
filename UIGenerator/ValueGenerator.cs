using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using EmptyKeys.UserInterface.Generator.Values;
using EmptyKeys.UserInterface.Generator.Values.Effects;

namespace EmptyKeys.UserInterface.Generator
{
    /// <summary>
    /// Implements generator for value types (values in resource dictionary, values for setters/triggers)
    /// </summary>
    public class ValueGenerator
    {
        /// <summary>
        /// Gets the generators.
        /// </summary>
        /// <value>
        /// The generators.
        /// </value>
        public Dictionary<Type, IGeneratorValue> Generators
        {
            get;
            private set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValueGenerator"/> class.
        /// </summary>
        public ValueGenerator()
        {
            Generators = new Dictionary<Type, IGeneratorValue>();

            IGeneratorValue primitiveValue = new PrimitiveGeneratorValue<bool>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<byte>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<sbyte>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<short>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<ushort>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<int>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<uint>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<long>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<ulong>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<char>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<double>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<float>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            primitiveValue = new PrimitiveGeneratorValue<string>();
            Generators.Add(primitiveValue.ValueType, primitiveValue);

            IGeneratorValue brushValue = new BrushGeneratorValue<SolidColorBrush>();
            Generators.Add(brushValue.ValueType, brushValue);

            brushValue = new BrushGeneratorValue<LinearGradientBrush>();
            Generators.Add(brushValue.ValueType, brushValue);

            brushValue = new BrushGeneratorValue<RadialGradientBrush>();
            Generators.Add(brushValue.ValueType, brushValue);

            brushValue = new BrushGeneratorValue<ImageBrush>();
            Generators.Add(brushValue.ValueType, brushValue);

            IGeneratorValue bitmap = new BitmapImageGeneratorValue();
            Generators.Add(bitmap.ValueType, bitmap);

            IGeneratorValue resource = new ResourceExtGeneratorValue();
            Generators.Add(resource.ValueType, resource);

            IGeneratorValue dataTemplate = new DataTemplateGeneratorValue();
            Generators.Add(dataTemplate.ValueType, dataTemplate);

            IGeneratorValue controlTemplate = new ControlTemplateGeneratorValue();
            Generators.Add(controlTemplate.ValueType, controlTemplate);

            IGeneratorValue itemsPanel = new ItemsPanelTemplateGeneratorValue();
            Generators.Add(itemsPanel.ValueType, itemsPanel);

            IGeneratorValue style = new StyleGeneratorValue();
            Generators.Add(style.ValueType, style);

            IGeneratorValue sound = new SoundSourceGeneratorValue();
            Generators.Add(sound.ValueType, sound);

            IGeneratorValue inputMap = new InputMapGeneratorValue();
            Generators.Add(inputMap.ValueType, inputMap);

            IGeneratorValue thickness = new ThicknessGeneratorValue();
            Generators.Add(thickness.ValueType, thickness);

            IGeneratorValue cornerRadius = new CornerRadiusGeneratorValue();
            Generators.Add(cornerRadius.ValueType, cornerRadius);

            IGeneratorValue point = new PointGeneratorValue();
            Generators.Add(point.ValueType, point);

            IGeneratorValue doubleAnim = new DoubleAnimationGeneratorValue();
            Generators.Add(doubleAnim.ValueType, doubleAnim);

            IGeneratorValue brushAnim = new SolidColorBrushAnimGeneratorValue();
            Generators.Add(brushAnim.ValueType, brushAnim);

            IGeneratorValue colorAnim = new ColorAnimationGeneratorValue();
            Generators.Add(colorAnim.ValueType, colorAnim);

            IGeneratorValue thicknessAnim = new ThicknessAnimationGeneratorValue();
            Generators.Add(thicknessAnim.ValueType, thicknessAnim);

            IGeneratorValue pointAnim = new PointAnimationGeneratorValue();
            Generators.Add(pointAnim.ValueType, pointAnim);

            foreach (Type keyFrameAnimationType in new[] { typeof(DoubleAnimationUsingKeyFrames), typeof(ColorAnimationUsingKeyFrames), typeof(ObjectAnimationUsingKeyFrames) })
            {
                IGeneratorValue keyFrameAnim = new KeyFrameAnimationGeneratorValue(keyFrameAnimationType);
                Generators.Add(keyFrameAnim.ValueType, keyFrameAnim);
            }

            IGeneratorValue storyboard = new StoryboardGeneratorValue();
            Generators.Add(storyboard.ValueType, storyboard);

            IGeneratorValue rectangle = new RectangleGeometryGeneratorValue();
            Generators.Add(rectangle.ValueType, rectangle);

            IGeneratorValue ellipse = new EllipseGeometryGeneratorValue();
            Generators.Add(ellipse.ValueType, ellipse);

            IGeneratorValue line = new LineGeometryGeneratorValue();
            Generators.Add(line.ValueType, line);

            IGeneratorValue drawingImage = new DrawingImageGeneratorValue();
            Generators.Add(drawingImage.ValueType, drawingImage);

            IGeneratorValue geometryGroup = new GeometryGroupGeneratorValue();
            Generators.Add(geometryGroup.ValueType, geometryGroup);

            IGeneratorValue combinedGeometry = new CombinedGeometryGeneratorValue();
            Generators.Add(combinedGeometry.ValueType, combinedGeometry);

            foreach (Type pathType in new[] { typeof(StreamGeometry), typeof(PathGeometry) })
            {
                IGeneratorValue path = new PathGeometryGeneratorValue(pathType);
                Generators.Add(path.ValueType, path);
            }

            IGeneratorValue color = new ColorGeneratorValue();
            Generators.Add(color.ValueType, color);

            IGeneratorValue fontFamily = new FontFamilyGeneratorValue();
            Generators.Add(fontFamily.ValueType, fontFamily);

            IGeneratorValue fontWeight = new FontWeightGeneratorValue();
            Generators.Add(fontWeight.ValueType, fontWeight);

            IGeneratorValue directionalBlur = new DirectionalBlurEffectGeneratorValue();
            Generators.Add(directionalBlur.ValueType, directionalBlur);

            IGeneratorValue customEffect = new CustomEffectGeneratorValue();
            Generators.Add(customEffect.ValueType, customEffect);

            foreach (Type transformType in new[] { typeof(TranslateTransform), typeof(ScaleTransform), typeof(RotateTransform), typeof(SkewTransform), typeof(MatrixTransform), typeof(TransformGroup) })
            {
                IGeneratorValue transform = new TransformGeneratorValue(transformType);
                Generators.Add(transform.ValueType, transform);
            }
        }

        /// <summary>
        /// Processes the generators.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="value">The value.</param>
        /// <param name="baseName">Name of the base.</param>
        /// <param name="dictionary">The dictionary.</param>
        /// <returns></returns>
        public CodeExpression ProcessGenerators(CodeTypeDeclaration parentClass, CodeMemberMethod method, object value, string baseName, ResourceDictionary dictionary = null)
        {            
            if (value == null)
            {
                return new CodePrimitiveExpression(null);
            }

            IGeneratorValue generator;
            Type valueType = value.GetType();
            CodeExpression valueExpression = null;
            if (Generators.TryGetValue(valueType, out generator))
            {
                valueExpression = generator.Generate(parentClass, method, value, baseName, dictionary);
            }
            else if (valueType.IsEnum)
            {
                CodeTypeReferenceExpression typeReference = new CodeTypeReferenceExpression(valueType.Name);
                valueExpression = new CodeFieldReferenceExpression(typeReference, value.ToString());
            }
            else if (valueType.BaseType.Name.Contains("ViewModelLocatorBase"))
            {
                valueExpression = new CodeObjectCreateExpression(valueType);
            }
            else if (value is System.Windows.Controls.ContextMenu)
            {
                // a context menu setter value: a menu resource of the file is looked up (one menu, shared by the
                // elements that use it), a menu written in the setter is built here
                object resourceKey = CodeComHelper.FindResourceKey(value);
                if (resourceKey != null)
                {
                    valueExpression = new CodeObjectCreateExpression("ResourceReferenceExpression", CodeComHelper.GetResourceKeyExpression(resourceKey));
                }
                else
                {
                    TypeGenerator typeGenerator = new TypeGenerator();
                    valueExpression = typeGenerator.ProcessGenerators(value, parentClass, method, false);
                }
            }
            else if (value is System.Windows.Data.IValueConverter || value is System.Windows.Data.IMultiValueConverter)
            {
                // a converter resource, the bindings that use it get their own instance (CodeComHelper.GenerateBinding, GenerateMultiBinding)
                valueExpression = CodeComHelper.GenerateConverterInstance(method, value, baseName);
            }
            else if (value is System.Windows.Controls.DataTemplateSelector)
            {
                // a template selector resource, created again at every use like a converter
                valueExpression = CodeComHelper.GenerateTemplateSelectorInstance(parentClass, method, value, baseName);
            }
            else if (value is System.Windows.Data.Binding)
            {
                // a setter value (a trigger setter): the library copies the binding for every element the setter applies to
                valueExpression = CodeComHelper.GenerateBinding(method, (System.Windows.Data.Binding)value, baseName + "_b", EmptyKeys.UserInterface.Designer.GeneratedBindingsMode.Generated);
            }
            else if (value is System.Windows.Data.MultiBinding)
            {
                // a setter value: the library copies the MultiBinding and its bindings for every element
                valueExpression = CodeComHelper.GenerateMultiBinding(method, (System.Windows.Data.MultiBinding)value, baseName + "_mb", EmptyKeys.UserInterface.Designer.GeneratedBindingsMode.Generated);
            }
            else
            {
                valueExpression = new CodePrimitiveExpression("NOT SUPPORTED!");
                string errorText = string.Format("Type {0} not supported", valueType.Name);
                Console.WriteLine(errorText);

                CodeSnippetStatement error = new CodeSnippetStatement("#error " + errorText);
                method.Statements.Add(error);
            }

            return valueExpression;
        }
    }
}
