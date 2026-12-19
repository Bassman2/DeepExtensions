namespace DeepExtensions.SourceGenerators.Features;


internal sealed class GeneratorContext
{
    public GeneratorContext(
        INamedTypeSymbol typeSymbol,
        Compilation compilation,
        string className,
        string @namespace,
        bool hasLocalBaseClass
        //GeneratorFlags activeFlags
        )
    {
        TypeSymbol = typeSymbol;
        Compilation = compilation;
        ClassName = className;
        Namespace = @namespace;
        HasLocalBaseClass = hasLocalBaseClass;
        //ActiveFlags = activeFlags;
    }

    public INamedTypeSymbol TypeSymbol { get; }
    public Compilation Compilation { get; }
    public string ClassName { get; }
    public string Namespace { get; }
    public bool HasLocalBaseClass { get; }
    //public GeneratorFlags ActiveFlags { get; }
}

internal sealed class DeepFeatureDispatcher
{
    private readonly List<DeepFeatureBase> allFeatures;
   
    public DeepFeatureDispatcher(GeneratorContext generatorContext)
    {
        allFeatures = [
            new DeepCopyFeature(generatorContext),
            new DeepEqualFeature(generatorContext)
            //new DeepMapFeature(generatorContext),
            //new DeepDbFeature(generatorContext),
            //new DeepLdapFeature(generatorContext),
            //new DeepDtoFeature(generatorContext)
        ];

    }

    public void CreateClassFileUsings(StringBuilder sb)
        => allFeatures.ForEach(f => f.CreateClassFileUsings(sb));


    public void CreateClassFileBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
        => allFeatures.ForEach(f => f.CreateClassFileBody(sb, cl, className, hasLocalBaseClass));

    public void CreateClassFileExtensions(StringBuilder sb, string className)
         => allFeatures.ForEach(f => f.CreateClassFileExtensions(sb, className));

    public void CreateAdditionalFiles()
     => allFeatures.ForEach(f => f.CreateAdditionalFiles());

}
