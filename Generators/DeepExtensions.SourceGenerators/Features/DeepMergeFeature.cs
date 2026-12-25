namespace DeepExtensions.SourceGenerators.Features;

internal class DeepMergeFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepMergeAttribute;
    private readonly INamedTypeSymbol deepMergeIgnoreAttribute;

    public DeepMergeFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepMergeAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMergeAttribute")!;
        deepMergeIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepMergeIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateToAll, FeatureType, deepMergeAttribute, deepMergeIgnoreAttribute);
    }

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        using var _ = new Region(sb, FeatureName);
        sb.Append(
            $$"""
            public{{(hasLocalBaseClass ? " new" : "")}} void DeepMerge({{className}}? source, bool ignoreNulls = false)
            {
                if (source is null || ReferenceEquals(this, source)) return;
                DeepMerge(source, ignoreNulls, new HashSet<object>(ReferenceEqualityComparer.Instance));
            }

            public{{(hasLocalBaseClass ? " new" : "")}} void DeepMerge({{className}}? source, bool ignoreNulls, HashSet<object>? visited)
            {
                if (source is null || ReferenceEquals(this, source)) return;
                if (visited is not null && !visited.Add(source)) return;
                DeepMergeInternal(source, ignoreNulls, visited);
            }

            protected void DeepMergeInternal({{className}} source, bool ignoreNulls, HashSet<object>? visited)
            {

        """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        base.DeepMergeInternal(source, ignoreNulls, visited);");
        }

        foreach (var p in LoopOverProperties(cl, deepMergeIgnoreAttribute))
        {
            sb.Append("        ");
            sb.AppendLine((p.PropType, p.IsPropertyNullable) switch
            {
                (PropertyTypeCategory.Value, _)             /**/ => $"if ((!ignoreNulls || source.{p.PropName} is not null) && !Equals(this.{p.PropName}, source.{p.PropName})) this.{p.PropName} = source.{p.PropName};",
                (PropertyTypeCategory.ValueArray, _)        /**/ => $"if (!ignoreNulls || source.{p.PropName} is not null) this.{p.PropName} = [.. source.{p.PropName}];",
                (PropertyTypeCategory.ValueList, _)         /**/ => $"DeepComparer.MergeValueItems(this.{p.PropName}, source.{p.PropName}, ignoreNulls);",
                (PropertyTypeCategory.Reference, false)     /**/ => $"this.{p.PropName}.DeepMerge(source.{p.PropName}, ignoreNulls, visited);",
                (PropertyTypeCategory.Reference, true)      /**/ => $"this.{p.PropName} = DeepComparer.MergeReference(this.{p.PropName}, source.{p.PropName}, ignoreNulls, visited);",
                (PropertyTypeCategory.ReferenceArray, _)    /**/ => $"this.{p.PropName} = DeepComparer.MergeReferenceArray(this.{p.PropName}, source.{p.PropName}, ignoreNulls, visited);",
                (PropertyTypeCategory.ReferenceList, _)     /**/ => $"DeepComparer.MergeReferenceItems(this.{p.PropName}, source.{p.PropName}, ignoreNulls, visited);",

  
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("    }");
    }

}
