namespace DeepExtensions.SourceGenerators;

internal static class PropertyTypeClassifier
{
    public static PropertyTypeCategory Classify(IPropertySymbol prop, INamedTypeSymbol? propertyAttribute, INamedTypeSymbol? specialAttribute)
    {
        // Check for special attribute 
        if (specialAttribute is not null && prop.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, specialAttribute)))
        {
            return PropertyTypeCategory.Special;
        }

        // Check for converter attribute 
        if (propertyAttribute is not null && prop.GetAttributes().FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, propertyAttribute)) is { NamedArguments: var args })
        {
            if (args.Any(a => a.Key == "Converter" && !a.Value.IsNull))
            {
                return PropertyTypeCategory.ConverterFunc;
            }

            if (args.Any(a => a.Key == "ConverterType" && !a.Value.IsNull))
            {
                return PropertyTypeCategory.ConverterClass;
            }
        }
  
        ITypeSymbol typeSymbol = prop.Type;

        // Check for reference or value array
        if (typeSymbol is IArrayTypeSymbol arrayType)
        {
            if (arrayType.ElementType is INamedTypeSymbol elementType && elementType.IsReferenceType && elementType.SpecialType != SpecialType.System_String)
            {
                return PropertyTypeCategory.ReferenceArray;
            }
            else
            {
                return PropertyTypeCategory.ValueArray;
            }
        }
        // single data Type
        else if (typeSymbol is INamedTypeSymbol namedType)
        {
            var iListInterface = namedType.AllInterfaces
                .Prepend(namedType)
                .FirstOrDefault(i => i.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IList_T);

            var elementType = typeSymbol is IArrayTypeSymbol listType ? listType.ElementType : iListInterface?.TypeArguments.FirstOrDefault();

            // reference type without string
            if (elementType is INamedTypeSymbol namedElem && namedElem.IsReferenceType && namedElem.SpecialType != SpecialType.System_String)
            {
                return PropertyTypeCategory.ReferenceList;
            }
            // value type and string
            else if (elementType is not null)
            {
                return PropertyTypeCategory.ValueList;
            }
            // reference type without string
            else if (namedType.IsReferenceType && namedType.SpecialType != SpecialType.System_String)
            {
                // is nullable reference type
                if (namedType.NullableAnnotation == NullableAnnotation.Annotated)
                {
                    return PropertyTypeCategory.NullableReference;
                }
                else
                {
                    return PropertyTypeCategory.Reference;
                }
            }
            return PropertyTypeCategory.Value;
        }
        return PropertyTypeCategory.Unknown;
    }
}
