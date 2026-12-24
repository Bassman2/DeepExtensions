namespace DeepExtensions.SourceGenerators.Features;

internal class DeepPatchFeature : DeepFeatureBase
{
    //private readonly INamedTypeSymbol deepDbAttribute = null!;
    //private readonly INamedTypeSymbol deepDbPropertyAttribute = null!;
    //private readonly INamedTypeSymbol deepDbIgnoreAttribute = null!;
    //private readonly INamedTypeSymbol deepDbPrimaryKeyAttribute = null!;

    public DeepPatchFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        //deepDbAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbAttribute")!;
        //deepDbPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbPropertyAttribute")!;
        //deepDbIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbIgnoreAttribute")!;
        //deepDbPrimaryKeyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbPrimaryKeyAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepPatchNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }
}
