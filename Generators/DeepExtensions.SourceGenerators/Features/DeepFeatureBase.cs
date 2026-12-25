namespace DeepExtensions.SourceGenerators.Features;

internal abstract class DeepFeatureBase
{
    protected Compilation Compilation { get; }
    
    protected SourceProductionContext Context { get; }

    public string FeatureName { get; }

    public DeepFeatureTypes FeatureType { get; }

    public DeepFeatureBase(GeneratorContext generatorContext, string featureName, DeepFeatureTypes featureType)
    {
        Compilation = generatorContext.Compilation;
        Context = generatorContext.Context;
        FeatureName = featureName;
        FeatureType = featureType;
    }

    public abstract void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection);

    public virtual bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data) => true;

    public virtual string[] GetUsings() => [];

    public virtual string[] GetInterfaces(string className) => [];

    public virtual void CreateEmptyConstructor(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    { }

    public virtual void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    { }

    public virtual void CreateExtensions(StringBuilder sb, string className)
    { } 

    public virtual void CreateAdditionalFiles(INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    { }

    #region Helper Methods

    protected IEnumerable<PropertyData> LoopOverProperties(INamedTypeSymbol cl, INamedTypeSymbol ignoreAttibut, INamedTypeSymbol? propertyAttribute = null, INamedTypeSymbol? specialAttribute = null)
    {
        return
            cl.GetMembers().
            OfType<IPropertySymbol>().
            Where(p => !p.GetAttributes().Any(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, ignoreAttibut))).
            Select(p => PropertyTypeClassifier.Classify(p, propertyAttribute, specialAttribute));
            //Select(p => new PropertyData(p, p.Name, PropertyTypeClassifier.Classify(p, propertyAttribute, specialAttribute)));
            //Select(p => new PropData(p, p.Name, ClassifyPropertyType(p, propertyAttribute)));
    }

    protected bool HasAttribute(IPropertySymbol prop, INamedTypeSymbol attribute)
    {
        return prop.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute));
    }

    protected string? GetAttributeStringValue(IPropertySymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is string val ? val : null;
    }

    protected string? GetAttributeStringValue(INamedTypeSymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is string val ? val : null;
    }

    protected bool? GetAttributeBoolValue(IPropertySymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is bool val ? val : null;
    }

    protected bool? GetAttributeBoolValue(INamedTypeSymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute))?.ConstructorArguments.FirstOrDefault().Value is bool val ? val : null;
    }
    protected AttributeData? GetAttribute(IPropertySymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute));
    }

    protected AttributeData? GetAttribute(INamedTypeSymbol obj, INamedTypeSymbol attribute)
    {
        return obj.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attribute));
    }

    protected bool IsPartial(INamedTypeSymbol cl)
    {
        return cl.DeclaringSyntaxReferences
            .Select(syntaxRef => syntaxRef.GetSyntax())
            .OfType<TypeDeclarationSyntax>()
            .Any(typeSyntax => typeSyntax.Modifiers.Any(SyntaxKind.PartialKeyword));
    }

    private static bool IsScannableClass(INamedTypeSymbol cl)
    {
        return cl.DeclaringSyntaxReferences.Length > 0;
    }

    #endregion
}
