namespace DeepExtensions.SourceGenerators;

partial class DeepExtensionsGenerator
{
    // DeepCopy
    private const string DeepCopyAttributeName = "DeepExtensions.DeepCopyAttribute";
    private const string DeepCopyIgnoreAttributeName = "DeepExtensions.DeepCopyIgnoreAttribute";

    private INamedTypeSymbol DeepCopyAttribute = null!;
    private INamedTypeSymbol DeepCopyIgnoreAttribute = null!;

    // DeepEqual
    private const string DeepEqualAttributeName = "DeepExtensions.DeepEqualAttribute";
    private const string DeepEqualIgnoreAttributeName = "DeepExtensions.DeepEqualIgnoreAttribute";

    private INamedTypeSymbol DeepEqualAttribute = null!;
    private INamedTypeSymbol DeepEqualIgnoreAttribute = null!;

    // DeepDto
    private const string DeepDtoAttributeName = "DeepExtensions.DeepDtoAttribute";
    private const string DeepDtoPropertyAttributeName = "DeepExtensions.DeepDtoPropertyAttribute";
    private const string DeepDtoIgnoreAttributeName = "DeepExtensions.DeepDtoIgnoreAttribute";

    private INamedTypeSymbol DeepDtoAttribute = null!;
    private INamedTypeSymbol DeepDtoPropertyAttribute = null!;
    private INamedTypeSymbol DeepDtoIgnoreAttribute = null!;

    // DeepLdap
    private const string DeepLdapAttributeName = "DeepExtensions.DeepLdapAttribute";
    private const string DeepLdapPropertyAttributeName = "DeepExtensions.DeepLdapPropertyAttribute";
    private const string DeepLdapIgnoreAttributeName = "DeepExtensions.DeepLdapIgnoreAttribute";

    private INamedTypeSymbol DeepLdapAttribute = null!;
    private INamedTypeSymbol DeepLdapPropertyAttribute = null!;
    private INamedTypeSymbol DeepLdapIgnoreAttribute = null!;

    // DeepDb
    private const string DeepDbAttributeName = "DeepExtensions.DeepDbAttribute";
    private const string DeepDbPropertyAttributeName = "DeepExtensions.DeepDbPropertyAttribute";
    private const string DeepDbIgnoreAttributeName = "DeepExtensions.DeepDbIgnoreAttribute";
    private const string DeepDbPrimaryKeyAttributeName = "DeepExtensions.DeepDbPrimaryKeyAttribute";

    private INamedTypeSymbol DeepDbAttribute = null!;
    private INamedTypeSymbol DeepDbPropertyAttribute = null!;
    private INamedTypeSymbol DeepDbIgnoreAttribute = null!;
    private INamedTypeSymbol DeepDbPrimaryKeyAttribute = null!;

    // DeepMap
    private const string DeepMapAttributeName = "DeepExtensions.DeepMapAttribute";
    private const string DeepMapIgnoreAttributeName = "DeepExtensions.DeepMapIgnoreAttribute";
    private const string DeepMapPropertyAttributeName = "DeepExtensions.DeepMapPropertyAttribute";
    private const string DeepMapListPropertyAttributeName = "DeepExtensions.DeepMapListPropertyAttribute";

    private INamedTypeSymbol DeepMapAttribute = null!;
    private INamedTypeSymbol DeepMapIgnoreAttribute = null!;
    private INamedTypeSymbol DeepMapPropertyAttribute = null!;
    private INamedTypeSymbol DeepMapListPropertyAttribute = null!;

    protected void CreateAttributeSymbols(Compilation compilation)
    {
        DeepCopyAttribute = compilation.GetTypeByMetadataName(DeepCopyAttributeName)!;
        DeepCopyIgnoreAttribute = compilation.GetTypeByMetadataName(DeepCopyIgnoreAttributeName)!;

        DeepEqualAttribute = compilation.GetTypeByMetadataName(DeepEqualAttributeName)!;
        DeepEqualIgnoreAttribute = compilation.GetTypeByMetadataName(DeepEqualIgnoreAttributeName)!;

        DeepLdapAttribute = compilation.GetTypeByMetadataName(DeepLdapAttributeName)!;
        DeepLdapPropertyAttribute = compilation.GetTypeByMetadataName(DeepLdapPropertyAttributeName)!;
        DeepLdapIgnoreAttribute = compilation.GetTypeByMetadataName(DeepLdapIgnoreAttributeName)!;
        
        DeepDtoAttribute = compilation.GetTypeByMetadataName(DeepDtoAttributeName)!;
        DeepDtoPropertyAttribute = compilation.GetTypeByMetadataName(DeepDtoPropertyAttributeName)!;
        DeepDtoIgnoreAttribute = compilation.GetTypeByMetadataName(DeepDtoIgnoreAttributeName)!;

        DeepDbAttribute = compilation.GetTypeByMetadataName(DeepDbAttributeName)!;
        DeepDbPropertyAttribute = compilation.GetTypeByMetadataName(DeepDbPropertyAttributeName)!;
        DeepDbIgnoreAttribute = compilation.GetTypeByMetadataName(DeepDbIgnoreAttributeName)!;
        DeepDbPrimaryKeyAttribute = compilation.GetTypeByMetadataName(DeepDbPrimaryKeyAttributeName)!;

        DeepMapAttribute = compilation.GetTypeByMetadataName(DeepMapAttributeName)!;
        DeepMapIgnoreAttribute = compilation.GetTypeByMetadataName(DeepMapIgnoreAttributeName)!;
        DeepMapPropertyAttribute = compilation.GetTypeByMetadataName(DeepMapPropertyAttributeName)!;
        DeepMapListPropertyAttribute = compilation.GetTypeByMetadataName(DeepMapListPropertyAttributeName)!;
    }

    

}
