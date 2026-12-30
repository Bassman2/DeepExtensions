namespace DeepExtensions.SourceGenerators.Features;

internal class DeepResetFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepResetAttribute = null!;
    private readonly INamedTypeSymbol deepResetPropertyAttribute = null!;
    private readonly INamedTypeSymbol deepResetIgnoreAttribute = null!;

    public DeepResetFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepResetAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepResetAttribute")!;
        deepResetPropertyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepResetPropertyAttribute")!;
        deepResetIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepResetIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateToAll, FeatureType, deepResetAttribute, deepResetIgnoreAttribute);
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepResetNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        var modifier = hasLocalBaseClass ? " override" : (cl.IsSealed ? "" : " virtual");

        using var _ = new Region(sb, FeatureName);

        // only if it has no base class
        if (!hasLocalBaseClass)
        {
            sb.AppendLine(
                """
                    public void DeepReset()
                    {
                        DeepReset(new HashSet<object>(ReferenceEqualityComparer.Instance));
                    }

                """);
        }
        sb.AppendLine(
            $$"""
            public{{modifier}} void DeepReset(HashSet<object>? visited)
            {
                if (visited is not null && !visited.Add(this))
                {
                    return;
                }
                DeepResetInternal(visited);
            }

            protected{{modifier}} void DeepResetInternal(HashSet<object>? visited)
            {
            """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        base.DeepResetInternal(visited);");
        }

        foreach (var p in LoopOverProperties(cl, deepResetIgnoreAttribute))
        {
            sb.Append("        ");

            // check if [DeepResetProperty(...)] is available
            if (TryGetDeepResetOverride(p.Prop, deepResetPropertyAttribute, out var resetExpression))
            {
                sb.AppendLine($"this.{p.PropName} = {resetExpression};");
                continue;
            }

            // default reset depending on PropertyTypeCategory
            sb.AppendLine((p.PropType, p.IsPropertyNullable) switch
            {
                (PropertyTypeCategory.Value, false)         /**/ => $"this.{p.PropName} = default!;",
                (PropertyTypeCategory.Value, true)          /**/ => $"this.{p.PropName} = null;",
                (PropertyTypeCategory.Reference, _)      /**/ => $"this.{p.PropName}?.DeepReset(visited);",
                (PropertyTypeCategory.ValueArray, false)    /**/ => $"this.{p.PropName} = [];",
                (PropertyTypeCategory.ValueArray, true)     /**/ => $"this.{p.PropName} = null;",
                (PropertyTypeCategory.ReferenceArray, false)/**/ => $"this.{p.PropName} = [];",
                (PropertyTypeCategory.ReferenceArray, true) /**/ => $"this.{p.PropName} = null;",
                (PropertyTypeCategory.ValueList, false)     /**/ => $"this.{p.PropName}?.Clear();",
                (PropertyTypeCategory.ValueList, true)      /**/ => $"this.{p.PropName} = null;",
                (PropertyTypeCategory.ReferenceList, false) /**/ => $"this.{p.PropName}?.Clear();",
                (PropertyTypeCategory.ReferenceList, true)  /**/ => $"this.{p.PropName} = null;",
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("    }");
    }

    #region Private Methods

    private static bool TryGetDeepResetOverride(IPropertySymbol prop, INamedTypeSymbol? deepResetPropertyAttribute, out string resetExpression)
    {
        var attr = prop.GetAttributes().FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, deepResetPropertyAttribute));

        if (attr is null || attr.ConstructorArguments.Length == 0)
        {
            resetExpression = string.Empty;
            return false;
        }

        resetExpression = Format(attr.ConstructorArguments[0]);
        return true;
    }

    private static string Format(TypedConstant c) => c switch
    {
        { IsNull: true } => "null",
        { Kind: TypedConstantKind.Array } => $"[{string.Join(", ", c.Values.Select(Format))}]",
        _ => c.ToCSharpString()
    };

    #endregion
}
