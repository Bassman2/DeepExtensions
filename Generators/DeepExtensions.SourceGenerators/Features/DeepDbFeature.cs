namespace DeepExtensions.SourceGenerators.Features;

internal class DeepDbFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepDbAttribute;
    private readonly INamedTypeSymbol deepDbPropertyAttribute;
    private readonly INamedTypeSymbol deepDbIgnoreAttribute;
    private readonly INamedTypeSymbol deepDbPrimaryKeyAttribute;

    public DeepDbFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepDbAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbAttribute")!;
        deepDbPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPropertyAttribute")!;
        deepDbIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbIgnoreAttribute")!;
        deepDbPrimaryKeyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDbPrimaryKeyAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateClassOnly, FeatureType, deepDbAttribute, deepDbIgnoreAttribute);
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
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

        string tableName = GetAttributeStringValue(cl, deepDbAttribute) ?? className;

        List<string> insertColumnList = [];
        List<string> selectColumnList = [];
        List<string> primKeyColumnList = [];
        foreach (var p in LoopOverProperties(cl, deepDbIgnoreAttribute))
        {
            insertColumnList.Add(p.PropName);

            if (GetAttributeBoolValue(p.Prop, deepDbPrimaryKeyAttribute) ?? false)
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

        foreach (var p in LoopOverProperties(cl, deepDbIgnoreAttribute))
        {
            if (GetAttributeBoolValue(p.Prop, deepDbPrimaryKeyAttribute) ?? false)
            {
                continue; // Skip auto-generated primary key properties
            }

            string propertyName = p.PropName;
            string columnName = GetAttributeStringValue(p.Prop, deepDbPropertyAttribute) ?? propertyName;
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

        foreach (var p in LoopOverProperties(cl, deepDbIgnoreAttribute))
        {
            string propertyName = p.PropName;
            string columnName = GetAttributeStringValue(p.Prop, deepDbPropertyAttribute) ?? propertyName;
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