namespace DeepExtensions.SourceGenerators.Features;

internal class DeepDiffFeature : DeepFeatureBase
{
    //private readonly INamedTypeSymbol DeepDbAttribute = null!;
    //private readonly INamedTypeSymbol DeepDbPropertyAttribute = null!;
    //private readonly INamedTypeSymbol DeepDbIgnoreAttribute = null!;
    //private readonly INamedTypeSymbol DeepDbPrimaryKeyAttribute = null!;

    public DeepDiffFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        //DeepDbAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbAttribute")!;
        //DeepDbPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPropertyAttribute")!;
        //DeepDbIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbIgnoreAttribute")!;
        //DeepDbPrimaryKeyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPrimaryKeyAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
    {
        
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepDiffNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }
}
