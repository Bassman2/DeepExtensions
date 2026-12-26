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
            // default class
            new DeepCopyFeature(generatorContext, "DeepCopy", DeepFeatureTypes.Copy),
            new DeepDiffFeature(generatorContext, "DeepDiff", DeepFeatureTypes.Diff),
            new DeepDtoFeature(generatorContext, "DeepDto", DeepFeatureTypes.Dto),
            new DeepEqualFeature(generatorContext, "DeepEqual", DeepFeatureTypes.Equal),
            new DeepLogFeature(generatorContext, "DeepLog", DeepFeatureTypes.Log),
            new DeepMergeFeature(generatorContext, "DeepMerge", DeepFeatureTypes.Merge),
            new DeepPatchFeature(generatorContext, "DeepPatch", DeepFeatureTypes.Patch),
            new DeepResetFeature(generatorContext, "DeepReset", DeepFeatureTypes.Reset),

            // MVVM
            new DeepMapFeature(generatorContext, "DeepMap", DeepFeatureTypes.Map),
            new DeepValidateFeature(generatorContext, "DeepValidate", DeepFeatureTypes.Validate),

            // special
            new DeepDbFeature(generatorContext, "DeepDb", DeepFeatureTypes.Db),
            new DeepLdapFeature(generatorContext, "DeepLdap", DeepFeatureTypes.Ldap)
        ];

    }

    public void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
         => allFeatures.ForEach(f => f.CollectClasses(allClasses, classCollection));

    public bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data, DeepFeatureTypes flag)
        //=> allFeatures.Where(f => flag.HasFlag(f.FeatureType)).ToList().ForEach(f => f.CheckForErrorsAndWarnings(cl, data));
        => allFeatures.Where(f => flag.HasFlag(f.FeatureType)).All(f => f.CheckForErrorsAndWarnings(cl, data));

    public void CreateUsings(StringBuilder sb, DeepFeatureTypes flag)
    {
        var list = allFeatures.Where(f => flag.HasFlag(f.FeatureType)).SelectMany(f => f.GetUsings()).Distinct();
        string str = string.Join("\r\n", list.Select(u => $"using {u};"));
        sb.AppendLine(str);
    }

    public void CreateInterfaces(StringBuilder sb, string className, DeepFeatureTypes flag)
    {
        var list = allFeatures.Where(f => flag.HasFlag(f.FeatureType)).SelectMany(f => f.GetInterfaces(className)).Distinct();
        if (list.Any())
        {
            string str = string.Join(", ", list);
            sb.AppendLine($" : {str}");
        }
        else
        { 
            sb.AppendLine();
        }
    }
       

    public void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass, DeepFeatureTypes flag)
        => allFeatures.Where(f => flag.HasFlag(f.FeatureType)).ToList().ForEach(f => f.CreateBody(sb, cl, className, hasLocalBaseClass));

    public string CreateExtensions(string className, DeepFeatureTypes flag)
    {
        var sb = new StringBuilder();
        allFeatures.Where(f => flag.HasFlag(f.FeatureType)).ToList().ForEach(f => f.CreateExtensions(sb, className));
        return sb.ToString();
    }

    public void CreateAdditionalFiles(INamedTypeSymbol cl, string className, bool hasLocalBaseClass, DeepFeatureTypes flag)
     => allFeatures.Where(f => flag.HasFlag(f.FeatureType)).ToList().ForEach(f => f.CreateAdditionalFiles(cl, className, hasLocalBaseClass));

}
