namespace DeepExtensions.SourceGenerators.Features;

internal abstract class DeepFeatureBase
{
    protected Compilation Compilation { get; }

    protected GeneratorContext Context { get; }

    

    private readonly INamedTypeSymbol DeepMapListPropertyAttribute = null!;

    //private const string DeepMapPropertyAttributeName = "DeepExtensions.DeepMapPropertyAttribute";
    //private const string DeepMapListPropertyAttributeName = "DeepExtensions.DeepMapListPropertyAttribute";

    //private INamedTypeSymbol DeepMapAttribute = null!;
    //private INamedTypeSymbol DeepMapIgnoreAttribute = null!;
    private readonly INamedTypeSymbol DeepMapPropertyAttribute = null!;


    public DeepFeatureBase(GeneratorContext context)
    {
        Compilation = context.Compilation;
        Context = context;
        DeepMapListPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapListPropertyAttribute")!;
        DeepMapPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapPropertyAttribute")!;
    }

    public virtual void CreateClassFileUsings(StringBuilder sb)
    { }

    public virtual void CreateClassFileBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    { }

    public virtual void CreateClassFileExtensions(StringBuilder sb, string className)
    { }

    public virtual void CreateAdditionalFiles()
    { }

    protected IEnumerable<PropData> LoopOverProperties(INamedTypeSymbol cl, INamedTypeSymbol ignoreAttibut)
    {
        return
            cl.GetMembers().
            OfType<IPropertySymbol>().
            Where(p => !p.GetAttributes().Any(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, ignoreAttibut))).
            Select(p => new PropData(p, p.Name, ClassifyPropertyType(p)));
    }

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

    public string? GetAttributeStringValue(IPropertySymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is string val ? val : null;
    }

    public string? GetAttributeStringValue(INamedTypeSymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is string val ? val : null;
    }

    public bool? GetAttributeBoolValue(IPropertySymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is bool val ? val : null;
    }

    public bool? GetAttributeBoolValue(INamedTypeSymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is bool val ? val : null;
    }
    public AttributeData? GetAttribute(IPropertySymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute));
    }

    public AttributeData? GetAttribute(INamedTypeSymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute));
    }
}
