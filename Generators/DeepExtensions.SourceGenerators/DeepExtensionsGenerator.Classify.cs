namespace DeepExtensions.SourceGenerators;

partial class DeepExtensionsGenerator
{
    //private enum TypeClass
    //{
    //    Unknown,
    //    ReferenceArray,
    //    ValueArray,
    //    ReferenceList,
    //    ValueList,
    //    Reference,
    //    NullableReference,
    //    Value,

    //    Special, // TODO find a better name

    //    // for map only
    //    ConverterFunc, 
    //    ConverterClass
    //}

    private TypeClass ClassifyPropertyType(IPropertySymbol prop, bool isMap = false)
    {
        // gives the complete list to the next view model and not each separately
        if (prop.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, DeepMapListPropertyAttribute)))
        {
            return TypeClass.Special;
        }

        ////////////////////
        //if (attributeSymbol is not null)
        //{
            // Passendes Attribut auf dem PropertySymbol suchen
        AttributeData? attributeData = prop.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, DeepMapPropertyAttribute));
        if (attributeData is not null)
        {
            // In NamedArguments nach "Converter" suchen und prüfen, ob der Wert nicht null ist
            bool hasNonNullConverter = attributeData.NamedArguments.Any(arg => arg.Key == "Converter" && !arg.Value.IsNull);
            if (hasNonNullConverter)
            {
                return TypeClass.ConverterFunc;
            }

            hasNonNullConverter = attributeData.NamedArguments.Any(arg => arg.Key == "ConverterType" && !arg.Value.IsNull);
            if (hasNonNullConverter)
            {
                return TypeClass.ConverterClass;
            }

            //// Optional: Falls du direkt das ITypedSymbol / INamedTypeSymbol des Converters brauchst:
            //TypedConstant converterArg = attributeData.NamedArguments.FirstOrDefault(arg => arg.Key == "Converter").Value;

            //if (!converterArg.IsNull && converterArg.Value is INamedTypeSymbol converterTypeSymbol)
            //{
            //    // Converter ist gesetzt und kein null!
            //}
        }
        





        //////////////


        ITypeSymbol typeSymbol = prop.Type;
        
        // array data type
        if (typeSymbol is IArrayTypeSymbol arrayType)
        {
            if (arrayType.ElementType is INamedTypeSymbol elementType && elementType.IsReferenceType && elementType.SpecialType != SpecialType.System_String)
            {
                return TypeClass.ReferenceArray;
            }
            else
            {
                return TypeClass.ValueArray;
            }
        }
        // single data Type
        else if (typeSymbol is INamedTypeSymbol namedType)
        {

            //var iListInterface = (typeSymbol as INamedTypeSymbol)?.AllInterfaces
            //    .Prepend(typeSymbol as INamedTypeSymbol)
            //    .FirstOrDefault(i => i?.IsGenericType == true && i.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.IList<T>");
            
            var iListInterface = namedType.AllInterfaces
                .Prepend(namedType)
                .FirstOrDefault(i => i.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IList_T);

            var elementType = typeSymbol is IArrayTypeSymbol listType ? listType.ElementType : iListInterface?.TypeArguments.FirstOrDefault();

            // reference type withou string
            if (elementType is INamedTypeSymbol namedElem && namedElem.IsReferenceType && namedElem.SpecialType != SpecialType.System_String)
            {
                return TypeClass.ReferenceList;
            }
            else if (elementType is not null)
            {
                return TypeClass.ValueList;
            }
            // 
            else if (namedType.IsReferenceType && namedType.SpecialType != SpecialType.System_String)
            {
                // is nullable reference type
                if (namedType.NullableAnnotation == NullableAnnotation.Annotated)
                {
                    return TypeClass.NullableReference; 
                }
                else
                {
                    return TypeClass.Reference;
                }
            }
            return TypeClass.Value;
        }
        return TypeClass.Unknown;
    }
}
