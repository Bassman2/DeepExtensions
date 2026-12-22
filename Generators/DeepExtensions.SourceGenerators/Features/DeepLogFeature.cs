using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions.SourceGenerators.Features
{
    internal class DeepLogFeature : DeepFeatureBase
    {
        //private readonly INamedTypeSymbol deepDbAttribute = null!;
        //private readonly INamedTypeSymbol deepDbPropertyAttribute = null!;
        //private readonly INamedTypeSymbol deepDbIgnoreAttribute = null!;
        //private readonly INamedTypeSymbol deepDbPrimaryKeyAttribute = null!;

        public DeepLogFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
        {
            //deepDbAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbAttribute")!;
            //deepDbPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbPropertyAttribute")!;
            //deepDbIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbIgnoreAttribute")!;
            //deepDbPrimaryKeyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.deepDbPrimaryKeyAttribute")!;
        }

        public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
        {
        }

        public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
        {
            if (!IsPartial(cl))
            {
                var location = cl.Locations.FirstOrDefault() ?? Location.None;
                Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepLogNoPartialModifieryError, location, cl.ToDisplayString()));
                return false;
            }
            return true;
        }
    }
}
