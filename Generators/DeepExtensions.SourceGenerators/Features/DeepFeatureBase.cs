namespace DeepExtensions.SourceGenerators.Features;

internal abstract class DeepFeatureBase
{
    protected Compilation Compilation { get; }
    
    protected SourceProductionContext Context { get; }

    public string FeatureName { get; }

    public DeepFeatureTypes FeatureType { get; }

    private readonly INamedTypeSymbol DeepMapListPropertyAttribute = null!;

    private readonly INamedTypeSymbol DeepMapPropertyAttribute = null!;


    public DeepFeatureBase(GeneratorContext generatorContext, string featureName, DeepFeatureTypes featureType)
    {
        Compilation = generatorContext.Compilation;
        Context = generatorContext.Context;
        FeatureName = featureName;
        FeatureType = featureType;

        // TODO remove 
        DeepMapListPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapListPropertyAttribute")!;
        DeepMapPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMapPropertyAttribute")!;
    }

    public abstract void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection);

    public virtual bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data) => true;

    public virtual string[] GetUsings() => [];

    public virtual string[] GetInterfaces(string className) => [];

    public virtual void CreateEmptyConstructor(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    { }

    public virtual void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    { }

    public virtual void CreateExtensions(StringBuilder sb, string className)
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

    protected bool HasAttribute(IPropertySymbol prop, INamedTypeSymbol attribute)
    {
        return prop.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute));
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

    #region CollectClasses

    //public void RecursiveScan(Dictionary<INamedTypeSymbol, GenData> classCollection, INamedTypeSymbol cl, INamedTypeSymbol ignoreAttr, DeepFeatureTypes flag)
    //{
    //    // throw error message if class is not partial
    //    //EnsureIsPartial(cl);

    //    // already in the collection with this flag
    //    if (Contains(classCollection, cl, flag)) return;

    //    // add to collection
    //    GetOrCreate(classCollection, cl).FeatureTypes |= flag;


    //    // loop over all base classes inside this assembly (DeclaringSyntaxReferences.Length > 0)
    //    //for (var current = cl.BaseType; current != null && /*current.DeclaringSyntaxReferences.Length > 0*/ /*&& current.SpecialType != SpecialType.System_Object*/; current = current.BaseType)

    //    for (var current = cl.BaseType; current != null && IsScannableClass(current); current = current.BaseType)
    //    {
    //        RecursiveScan(classCollection, current, ignoreAttr, flag);
    //    }

    //    // TODO: best prectise to make the recursive

    //    // loop over all properties without the ignoreAttr attribute
    //    var filteredProperties = cl.GetMembers().OfType<IPropertySymbol>()
    //        .Where(p => !p.GetAttributes().Any(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, ignoreAttr)));

    //    foreach (var prop in filteredProperties)
    //    {
    //        ScanType(classCollection, prop.Type, ignoreAttr, flag);
    //    }

    //    //foreach (var prop in filteredProperties)
    //    //{
    //    //    // check if it is an array type
    //    //    if (prop.Type is IArrayTypeSymbol arrayType && arrayType.ElementType is INamedTypeSymbol arrayElementType
    //    //        && arrayElementType.TypeKind == TypeKind.Class
    //    //        && arrayElementType.SpecialType != SpecialType.System_String
    //    //        && !arrayElementType.IsGenericType)
    //    //    {
    //    //        RecursiveScan(classCollection, arrayElementType, ignoreAttr, flag);
    //    //    }
    //    //    // check if it is a generic list type
    //    //    else if (prop.Type is INamedTypeSymbol genericType && genericType.IsGenericType)
    //    //    {
    //    //        var argsType = genericType.TypeArguments.OfType<INamedTypeSymbol>().Where(g =>
    //    //            g.TypeKind == TypeKind.Class &&
    //    //            g.SpecialType != SpecialType.System_String &&
    //    //            !g.IsGenericType);
    //    //        foreach (var argType in argsType)
    //    //        {
    //    //            RecursiveScan(classCollection, argType, ignoreAttr, flag);
    //    //        }
    //    //    }
    //    //    // check if it is a class type and not a string or generic type
    //    //    else if (prop.Type is INamedTypeSymbol classType
    //    //        && classType.TypeKind == TypeKind.Class
    //    //        && classType.SpecialType != SpecialType.System_String
    //    //        && !classType.IsGenericType)
    //    //    {
    //    //        RecursiveScan(classCollection, classType, ignoreAttr, flag);
    //    //    }
    //    //}
    //}

    //private void ScanType(Dictionary<INamedTypeSymbol, GenData> classCollection, ITypeSymbol type, INamedTypeSymbol ignoreAttr, DeepFeatureTypes flag)
    //{
    //    if (type is IArrayTypeSymbol arrayType)
    //    {
    //        // Unwrap array element type
    //        ScanType(classCollection, arrayType.ElementType, ignoreAttr, flag);
    //    }
    //    else if (type is INamedTypeSymbol namedType)
    //    {
    //        if (namedType.IsGenericType)
    //        {
    //            // Recursively inspect generic type arguments (e.g., List<T>, Dictionary<K, V>)
    //            foreach (var typeArg in namedType.TypeArguments)
    //            {
    //                ScanType(classCollection, typeArg, ignoreAttr, flag);
    //            }
    //        }
    //        else if (namedType.TypeKind == TypeKind.Class
    //              && namedType.SpecialType != SpecialType.System_String
    //              && IsScannableClass(namedType))
    //        {
    //            // Scan custom reference types defined in the current compilation
    //            RecursiveScan(classCollection, namedType, ignoreAttr, flag);
    //        }
    //    }
    //}

    protected bool IsPartial(INamedTypeSymbol cl)
    {
        return cl.DeclaringSyntaxReferences
            .Select(syntaxRef => syntaxRef.GetSyntax())
            .OfType<TypeDeclarationSyntax>()
            .Any(typeSyntax => typeSyntax.Modifiers.Any(SyntaxKind.PartialKeyword));
    }

    //protected bool IsPartial(INamedTypeSymbol cl) 
    //    => cl.DeclaringSyntaxReferences.Any(r => r.GetSyntax() is TypeDeclarationSyntax { Modifiers: var m } && m.Any(SyntaxKind.PartialKeyword));


    private static bool IsScannableClass(INamedTypeSymbol cl)
    {
        return cl.DeclaringSyntaxReferences.Length > 0;
    }

    //protected void EnsureIsPartial(INamedTypeSymbol cl)
    //{
    //    if (!IsPartial(cl))
    //    {
    //        var location = cl.Locations.FirstOrDefault() ?? Location.None;
    //        Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.NoPartialModifieryError, location, cl.ToDisplayString()));
    //    }
    //}

    //protected bool Contains(Dictionary<INamedTypeSymbol, GenData> classCollection, INamedTypeSymbol cl, DeepFeatureTypes flag)
    //{
    //    return classCollection.TryGetValue(cl, out var data) && data.FeatureTypes.HasFlag(flag);
    //}

    //protected GenData GetOrCreate(Dictionary<INamedTypeSymbol, GenData> classCollection, INamedTypeSymbol cl)
    //{
    //    if (!classCollection.TryGetValue(cl, out var data))
    //    {
    //        data = new();
    //        classCollection.Add(cl, data);
    //    }
    //    return data;
    //}

    //private void CreateTraceFile(Dictionary<INamedTypeSymbol, GenData> classCollection)
    //{

    //    StringBuilder sb = new();
    //    sb.AppendLine("/*");
    //    foreach (var cl in classCollection.OrderBy(c => c.Key.ToDisplayString()))
    //    {
    //        sb.AppendLine($"{cl.Key.ToDisplayString()} : {cl.Value.FeatureTypes}");
    //    }

    //    sb.AppendLine("*/");
    //    AddSource($"CollectorTrace.g.cs", sb.ToString());
    //}

    #endregion
}
