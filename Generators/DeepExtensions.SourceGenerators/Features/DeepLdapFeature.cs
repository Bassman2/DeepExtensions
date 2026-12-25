namespace DeepExtensions.SourceGenerators.Features;

internal class DeepLdapFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepLdapAttribute = null!;
    private readonly INamedTypeSymbol deepLdapPropertyAttribute = null!;
    private readonly INamedTypeSymbol deepLdapIgnoreAttribute = null!;

    public DeepLdapFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepLdapAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepLdapAttribute")!;
        deepLdapPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepLdapPropertyAttribute")!;
        deepLdapIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepLdapIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateClassOnly, FeatureType, deepLdapAttribute, deepLdapIgnoreAttribute);

        //foreach (var cl in allClasses.Where(cl => cl.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, DeepLdapAttribute))))
        //{
        //    // already in the collection with this flag
        //    if (Contains(classCollection, cl, DeepFeatureTypes.Ldap)) continue;

        //    // add to collection
        //    GetOrCreate(classCollection, cl).FeatureTypes |= DeepFeatureTypes.Ldap;
        //}
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepLdapNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    private class LdapProperty(string propName, string ldapAttributeName, IPropertySymbol prop)
    {
        public string PropName { get; } = propName;
        public string LdapAttributeName { get; } = ldapAttributeName;
        public IPropertySymbol Prop { get; } = prop;
    }

    private List<LdapProperty> ScanPropertiesLdap(INamedTypeSymbol cl)
    {
        List<LdapProperty> ldapProperties = [];
        foreach (var p in LoopOverProperties(cl, deepLdapIgnoreAttribute))
        {
            ldapProperties.Add(
                new LdapProperty(
                    p.PropName,
                    GetAttributeStringValue(p.Prop, deepLdapPropertyAttribute) ?? p.PropName,
                    p.Prop));
        }
        return ldapProperties;
    }
    public override string[] GetUsings()
        => [ "System.Collections.Generic",
            "System.Text",
            "System.Linq",
            "System.Runtime.CompilerServices",
            "System.DirectoryServices.Protocols",
            "System.Globalization" ];

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        var ldapProperties = ScanPropertiesLdap(cl);

        string ldapAttributes = string.Join(", ", ldapProperties.Select(c => $"\"{c.LdapAttributeName}\""));

        sb.AppendLine(
            $$"""
                #region Deep Ldap

                public static readonly string[] LdapAttributes = [ {{ldapAttributes}} ];  

                public static {{className}} FromSearchResultEntry(SearchResultEntry entry)
                {
                    if (entry is null) throw new ArgumentNullException(nameof(entry));

                    var result = new {{className}}();
            """);

        var distinguishedNameProperty = ldapProperties.FirstOrDefault(p => string.Equals(p.LdapAttributeName, "DistinguishedName", StringComparison.OrdinalIgnoreCase));
        if (distinguishedNameProperty is not null)
        {
            sb.AppendLine($"        result.{distinguishedNameProperty.PropName} = entry.DistinguishedName ?? string.Empty;");
        }
        sb.AppendLine(
            $$"""
                    foreach (DirectoryAttribute attr in entry.Attributes.Values)
                    {
                        if (attr.Count == 0) continue;

                        switch (attr.Name.ToLowerInvariant())
                        {
            """);

        foreach (var p in LoopOverProperties(cl, deepLdapIgnoreAttribute))
        {
            string propertyName = p.PropName;
            string adName = GetAttributeStringValue(p.Prop, deepLdapPropertyAttribute) ?? propertyName;
            string fullTypeName = p.Prop.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);


            sb.AppendLine($"            case \"{adName.ToLowerInvariant()}\":");

            switch (fullTypeName)
            {
            case "bool":
                sb.AppendLine($"                result.{propertyName} = bool.TryParse(attr[0]?.ToString(), out var b{propertyName}) ? b{propertyName} : false;");
                break;
            case "bool?":
                sb.AppendLine($"                result.{propertyName} = bool.TryParse(attr[0]?.ToString(), out var b{propertyName}) ? b{propertyName} : null;");
                break;
            case "short":
                sb.AppendLine($"                result.{propertyName} = short.TryParse(attr[0]?.ToString(), out var s{propertyName}) ? s{propertyName} : (short)0;");
                break;
            case "short?":
                sb.AppendLine($"                result.{propertyName} = short.TryParse(attr[0]?.ToString(), out var s{propertyName}) ? s{propertyName} : null;");
                break;
            case "int":
                sb.AppendLine($"                result.{propertyName} = int.TryParse(attr[0]?.ToString(), out var i{propertyName}) ? i{propertyName} : 0;");
                break;
            case "int?":
                sb.AppendLine($"                result.{propertyName} = int.TryParse(attr[0]?.ToString(), out var i{propertyName}) ? i{propertyName} : null;");
                break;
            case "long":
                sb.AppendLine($"                result.{propertyName} = long.TryParse(attr[0]?.ToString(), out var l{propertyName}) ? l{propertyName} : 0L;");
                break;
            case "long?":
                sb.AppendLine($"                result.{propertyName} = long.TryParse(attr[0]?.ToString(), out var l{propertyName}) ? l{propertyName} : null;");
                break;
            case "ushort":
                sb.AppendLine($"                result.{propertyName} = ushort.TryParse(attr[0]?.ToString(), out var s{propertyName}) ? s{propertyName} : (ushort)0;");
                break;
            case "ushort?":
                sb.AppendLine($"                result.{propertyName} = ushort.TryParse(attr[0]?.ToString(), out var s{propertyName}) ? s{propertyName} : null;");
                break;
            case "uint":
                sb.AppendLine($"                result.{propertyName} = uint.TryParse(attr[0]?.ToString(), out var ui{propertyName}) ? ui{propertyName} : (int.TryParse(attr[0]?.ToString(), out var i{propertyName}) ? unchecked((uint)i{propertyName}) : 0u);");
                break;
            case "uint?":
                sb.AppendLine($"                result.{propertyName} = uint.TryParse(attr[0]?.ToString(), out var ui{propertyName}) ? ui{propertyName} : (int.TryParse(attr[0]?.ToString(), out var i{propertyName}) ? unchecked((uint)i{propertyName}) : null);");
                break;
            case "ulong":
                sb.AppendLine($"                result.{propertyName} = ulong.TryParse(attr[0]?.ToString(), out var l{propertyName}) ? l{propertyName} : 0ul;");
                break;
            case "ulong?":
                sb.AppendLine($"                result.{propertyName} = ulong.TryParse(attr[0]?.ToString(), out var l{propertyName}) ? l{propertyName} : null;");
                break;
            case "string":
                sb.AppendLine($"                result.{propertyName} = attr[0]?.ToString() ?? string.Empty;");
                break;
            case "string?":
                sb.AppendLine($"                result.{propertyName} = attr[0]?.ToString();");
                break;
            case "global::System.Collections.Generic.List<string>":
                sb.AppendLine($"                result.{propertyName} = ((string[])attr.GetValues(typeof(string))).ToList();");
                break;
            case "string[]":
                sb.AppendLine($"                result.{propertyName} = attr.GetValues(typeof(string)) as string[] ?? [];");
                break;
            case "global::System.Guid":
                sb.AppendLine($"                result.{propertyName} = attr[0] is byte[] g{propertyName} && g{propertyName}.Length == 16 ? new Guid(g{propertyName}) : (Guid.TryParse(attr[0]?.ToString(), out var gs{propertyName}) ? gs{propertyName} : Guid.Empty);");
                break;
            case "global::System.Guid?":
                sb.AppendLine($"                result.{propertyName} = attr[0] is byte[] g{propertyName} && g{propertyName}.Length == 16 ? new Guid(g{propertyName}) : (Guid.TryParse(attr[0]?.ToString(), out var gs{propertyName}) ? gs{propertyName} : null);");
                break;
            case "global::System.DateTime":
                sb.AppendLine($"                result.{propertyName} = DateTime.TryParseExact(attr[0]?.ToString(), \"yyyyMMddHHmmss.f'Z'\", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dt{propertyName}) ? dt{propertyName} : DateTime.MinValue;");
                break;
            case "global::System.DateTime?":
                sb.AppendLine($"                result.{propertyName} = DateTime.TryParseExact(attr[0]?.ToString(), \"yyyyMMddHHmmss.f'Z'\", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dt{propertyName}) ? dt{propertyName} : null;");
                break;
            case "global::System.DateTimeOffset":
                sb.AppendLine($"                result.{propertyName} = DateTimeOffset.TryParseExact(attr[0]?.ToString(), \"yyyyMMddHHmmss.f'Z'\", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dto{propertyName}) ? dto{propertyName} : DateTimeOffset.MinValue;");
                break;
            case "global::System.DateTimeOffset?":
                sb.AppendLine($"                result.{propertyName} = DateTimeOffset.TryParseExact(attr[0]?.ToString(), \"yyyyMMddHHmmss.f'Z'\", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dto{propertyName}) ? dto{propertyName} : null;");
                break;
            case "byte[]":
                sb.AppendLine($"                result.{propertyName} = attr[0] is byte[] ba{propertyName} ? ba{propertyName} : new byte[0];");
                break;
            case "byte[]?":
                sb.AppendLine($"                result.{propertyName} = attr[0] is byte[] ba{propertyName} ? ba{propertyName} : null;");
                break;
            default:
                var underlyingType = (p.Prop.Type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullableType)
                    ? nullableType.TypeArguments[0]
                    : p.Prop.Type;

                if (underlyingType.TypeKind == TypeKind.Enum)
                {
                    bool isNullable = p.Prop.NullableAnnotation == NullableAnnotation.Annotated || p.Prop.Type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;
                    string enumTypeName = underlyingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

                    if (isNullable)
                    {
                        sb.AppendLine($"                result.{propertyName} = Enum.TryParse<{enumTypeName}>(attr[0]?.ToString(), true, out var e{propertyName}) ? e{propertyName} : null;");
                    }
                    else
                    {
                        sb.AppendLine($"                result.{propertyName} = Enum.TryParse<{enumTypeName}>(attr[0]?.ToString(), true, out var e{propertyName}) ? e{propertyName} : default;");
                    }
                }
                else
                {
                    sb.AppendLine($"                // TODO: Handle type {fullTypeName}");
                }
                break;
            }

            sb.AppendLine($"                break;");
        }
        sb.AppendLine(
            """
                        }
                    }
                    return result;
                }

                #endregion

            """);
    }

    public override void CreateExtensions(StringBuilder sb, string className)
    {
        using var _ = new Region(sb, FeatureName);
        sb.AppendLine(
            $$"""
                public static {{className}} To{{className}}(this SearchResultEntry entry)
                {
                    return {{className}}.FromSearchResultEntry(entry);
                }

                public static global::System.Collections.Generic.IEnumerable<{{className}}> To{{className}}(this SearchResultEntryCollection entries)
                {
                    if (entries is null) throw new ArgumentNullException(nameof(entries));

                    foreach (SearchResultEntry entry in entries)
                    {
                        yield return {{className}}.FromSearchResultEntry(entry);
                    }
                }

                public static global::System.Collections.Generic.IEnumerable<{{className}}> To{{className}}(this SearchResponse response)
                {
                    if (response is null) throw new ArgumentNullException(nameof(response));

                    return response.Entries.To{{className}}();
                }

                public static {{className}}? First{{className}}OrDefault(this SearchResponse response)
                {
                    if (response is null) throw new ArgumentNullException(nameof(response));

                    return response.Entries.Count > 0
                        ? {{className}}.FromSearchResultEntry(response.Entries[0])
                        : null;
                }

                public static SearchRequest Create{{className}}SearchRequest(string distinguishedName, string ldapFilter = "(objectClass=*)", SearchScope searchScope = SearchScope.Subtree)
                {
                    return new SearchRequest(distinguishedName, ldapFilter, searchScope, {{className}}.LdapAttributes);
                }
            """);
    }
}
