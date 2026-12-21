namespace DeepExtensions.SourceGenerators.Features;

internal class DeepDbFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol DeepDbAttribute = null!;
    private readonly INamedTypeSymbol DeepDbPropertyAttribute = null!;
    private readonly INamedTypeSymbol DeepDbIgnoreAttribute = null!;
    private readonly INamedTypeSymbol DeepDbPrimaryKeyAttribute = null!;

    public DeepDbFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        DeepDbAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbAttribute")!;
        DeepDbPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPropertyAttribute")!;
        DeepDbIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbIgnoreAttribute")!;
        DeepDbPrimaryKeyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPrimaryKeyAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
    {
        foreach (var cl in allClasses.Where(cl => cl.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, DeepDbAttribute))))
        {
            // already in the collection with this flag
            if (Contains(classCollection, cl, DeepFeatureTypes.Db)) continue;

            // add to collection
            GetOrCreate(classCollection, cl).FeatureTypes |= DeepFeatureTypes.Db;
        }
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepDbNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override string[] GetUsings() => [ "System.Data", "System.Data.Common" ];
    

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        sb.AppendLine("    #region Deep Db");
        sb.AppendLine();

        string tableName = GetAttributeStringValue(cl, DeepDbAttribute) ?? className;

        List<string> insertColumnList = [];
        List<string> selectColumnList = [];
        List<string> primKeyColumnList = [];
        foreach (var p in LoopOverProperties(cl, DeepDbIgnoreAttribute))
        {
            insertColumnList.Add(p.PropName);

            if (GetAttributeBoolValue(p.Prop, DeepDbPrimaryKeyAttribute) ?? false)
            {
                primKeyColumnList.Add(p.PropName);
            }
            else
            {
                selectColumnList.Add(p.PropName);
            }
        }
        string primaryKeyWhere = string.Join(", ", primKeyColumnList.Select(c => $"\\\"{c}\\\" = @{c}"));

        string insertColumns = string.Join(", ", insertColumnList.Select(c => $"\\\"{c}\\\""));
        string selectColumns = string.Join(", ", selectColumnList.Select(c => $"\\\"{c}\\\""));

        string insertParams = string.Join(", ", insertColumnList.Select(c => $"@{c}"));
        string selectParams = string.Join(", ", selectColumnList.Select(c => $"@{c}"));

        string updateSet = string.Join(", ", insertColumnList.Select(c => $"\\\"{c}\\\" = @{c}"));

        sb.AppendLine(
           $$"""
                public const string TableName = "{{tableName}}";
                public const string PrimaryKeyWhere = "{{primaryKeyWhere}}";
                public const string InsertColumns = "{{insertColumns}}";
                public const string SelectColumns = "{{selectColumns}}";
                public const string InsertParams = "{{insertParams}}";
                public const string SelectParams = "{{selectParams}}";
                public const string UpdateSet = "{{updateSet}}";
            
                public void BindToCommand(DbCommand command, string parameterPrefix = "@")
                {
                    if (command is null) throw new ArgumentNullException(nameof(command));
            """);

        foreach (var p in LoopOverProperties(cl, DeepDbIgnoreAttribute))
        {
            if (GetAttributeBoolValue(p.Prop, DeepDbPrimaryKeyAttribute) ?? false)
            {
                continue; // Skip auto-generated primary key properties
            }

            string propertyName = p.PropName;
            string columnName = GetAttributeStringValue(p.Prop, DeepDbPropertyAttribute) ?? propertyName;
            sb.AppendLine($"        command.AddParameter(parameterPrefix + \"{columnName}\", {propertyName});");
        }

        sb.AppendLine(
            $$"""
                }
               
                public static {{className}} FromDataRecord(IDataRecord record)
                {
                    if (record is null) throw new ArgumentNullException(nameof(record));

                    var result = new {{className}}();

                    for (int i = 0; i < record.FieldCount; i++)
                    {
                        if (record.IsDBNull(i)) continue;

                        switch (record.GetName(i).ToLowerInvariant())
                        {
            """);

        foreach (var p in LoopOverProperties(cl, DeepDbIgnoreAttribute))
        {
            string propertyName = p.PropName;
            string columnName = GetAttributeStringValue(p.Prop, DeepDbPropertyAttribute) ?? propertyName;
            string fullTypeName = p.Prop.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);


            sb.AppendLine($"            case \"{columnName.ToLowerInvariant()}\":");

            switch (fullTypeName)
            {
            case "int":
                sb.AppendLine($"                result.{propertyName} = record.GetInt32(i);");
                break;
            case "string":
                sb.AppendLine($"                result.{propertyName} = record.GetString(i);");
                break;
            case "long":
                sb.AppendLine($"                result.{propertyName} = record.GetInt64(i);");
                break;
            case "bool":
                sb.AppendLine($"                result.{propertyName} = record.GetBoolean(i);");
                break;
            case "System.Guid":
                sb.AppendLine($"                result.{propertyName} = record.GetGuid(i);");
                break;
            case "System.DateTime":
                sb.AppendLine($"                result.{propertyName} = record.GetDateTime(i);");
                break;
            default:
                sb.AppendLine($"                // TODO: Handle type {fullTypeName}");
                break;
            }

            sb.AppendLine($"                break;");
        }

        sb.Append(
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
                public static {{className}} To{{className}}(this IDataRecord record)
                {
                     return {{className}}.FromDataRecord(record);
                }
                
                //public static async IAsyncEnumerable<{{className}}> To{{className}}sAsync(this DbDataReader reader, [EnumeratorCancellation] CancellationToken cancellationToken = default)
                //{
                //    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                //    {
                //        yield return {{className}}.FromDataRecord(reader);
                //    }
                //}     
            """);
    }
}