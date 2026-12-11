using System.CodeDom;
using System.Windows;
using System.Windows.Media;

namespace EmptyKeys.UserInterface.Generator.Values
{
    /// <summary>
    /// Code shared by the geometry value generators.
    /// </summary>
    public static class GeometryGeneratorHelper
    {
        /// <summary>
        /// Generates the Transform of the geometry when it has one that changes it, or a binding of it.
        /// </summary>
        /// <param name="parentClass">The parent class.</param>
        /// <param name="method">The method.</param>
        /// <param name="target">The generated geometry.</param>
        /// <param name="geometry">The geometry.</param>
        /// <param name="baseName">Name of the base.</param>
        /// <param name="dictionary">The dictionary.</param>
        public static void GenerateTransform(CodeTypeDeclaration parentClass, CodeMemberMethod method, CodeExpression target, Geometry geometry, string baseName, ResourceDictionary dictionary)
        {
            if (!CodeComHelper.IsValidForFieldGenerator(geometry.ReadLocalValue(Geometry.TransformProperty)))
            {
                return;
            }

            Transform transform = geometry.Transform;
            if (transform == null || (transform.IsFrozen && transform.Value.IsIdentity))
            {
                return;
            }

            CodeExpression value = new ValueGenerator().ProcessGenerators(parentClass, method, transform, baseName + "_transform", dictionary);
            if (value != null)
            {
                method.Statements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(target, "Transform"), value));
            }
        }
    }
}
