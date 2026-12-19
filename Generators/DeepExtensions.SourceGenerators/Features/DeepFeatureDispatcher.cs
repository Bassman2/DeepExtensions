namespace DeepExtensions.SourceGenerators.Features;


internal sealed class GeneratorContext
{
    public GeneratorContext(SourceProductionContext context, Compilation compilation, ImmutableArray<BaseTypeDeclarationSyntax> syntax)
    {
        Context = context;
        Compilation = compilation;
        Syntax = syntax;
    }

    public SourceProductionContext Context { get; }
    public Compilation Compilation { get; }
    public ImmutableArray<BaseTypeDeclarationSyntax> Syntax { get; }
}

internal sealed class DeepFeatureDispatcher
{
    private readonly List<DeepFeatureBase> allFeatures;
   
    public DeepFeatureDispatcher(GeneratorContext generatorContext)
    {
        allFeatures = [
            new DeepCopyFeature(generatorContext),
            new DeepEqualFeature(generatorContext),
            new DeepMapFeature(generatorContext),
            new DeepDbFeature(generatorContext),
            new DeepLdapFeature(generatorContext),
            new DeepDtoFeature(generatorContext)
        ];

    }

    public void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
         => allFeatures.ForEach(f => f.CollectClasses(allClasses, classCollection));

    public void CreateClassFileUsings(StringBuilder sb)
        => allFeatures.ForEach(f => f.CreateClassFileUsings(sb));


    public void CreateClassFileBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
        => allFeatures.ForEach(f => f.CreateClassFileBody(sb, cl, className, hasLocalBaseClass));

    public void CreateClassFileExtensions(StringBuilder sb, string className)
         => allFeatures.ForEach(f => f.CreateClassFileExtensions(sb, className));

    public void CreateAdditionalFiles()
     => allFeatures.ForEach(f => f.CreateAdditionalFiles());

}
