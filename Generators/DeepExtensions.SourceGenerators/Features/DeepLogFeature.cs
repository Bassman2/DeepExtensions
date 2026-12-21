using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions.SourceGenerators.Features
{
    internal class DeepLogFeature : DeepFeatureBase
    {
        //private readonly INamedTypeSymbol DeepDbAttribute = null!;
        //private readonly INamedTypeSymbol DeepDbPropertyAttribute = null!;
        //private readonly INamedTypeSymbol DeepDbIgnoreAttribute = null!;
        //private readonly INamedTypeSymbol DeepDbPrimaryKeyAttribute = null!;

        public DeepLogFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
        {
            //DeepDbAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbAttribute")!;
            //DeepDbPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPropertyAttribute")!;
            //DeepDbIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbIgnoreAttribute")!;
            //DeepDbPrimaryKeyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPrimaryKeyAttribute")!;
        }

        public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
        {
        }
    }
}
