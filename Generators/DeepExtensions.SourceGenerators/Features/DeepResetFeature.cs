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
        using var _ = new Region(sb, FeatureName);
        sb.Append(
            $$"""
            public{{(hasLocalBaseClass ? " new" : "")}} void DeepReset()
            {
                DeepReset(new HashSet<object>(ReferenceEqualityComparer.Instance));
            }

            public{{(hasLocalBaseClass ? " new" : "")}} void DeepReset(HashSet<object>? visited)
            {
                if (visited is not null && !visited.Add(this))
                {
                    return;
                }
                DeepResetInternal(visited);
            }

            protected void DeepResetInternal(HashSet<object>? visited)
            {

        """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        base.DeepResetInternal(visited);");
        }

        foreach (var p in LoopOverProperties(cl, deepResetIgnoreAttribute))
        {
            sb.Append("        ");

            // 1. Prüfen, ob [DeepResetProperty(...)] vorhanden ist
            if (TryGetDeepResetOverride(p.Prop, out var resetExpression))
            {
                sb.AppendLine($"this.{p.PropName} = {resetExpression};");
                continue;
            }

            // 2. Standard-Reset je nach PropertyTypeCategory
            sb.AppendLine((p.PropType, p.IsPropertyNullable) switch
            {
                (PropertyTypeCategory.ReferenceArray, _)    /**/ => $"this.{p.PropName} = [];",
                (PropertyTypeCategory.ValueArray, _)        /**/ => $"this.{p.PropName} = [];",
                (PropertyTypeCategory.ReferenceList, _)     /**/ => $"this.{p.PropName}?.Clear();",
                (PropertyTypeCategory.ValueList, _)         /**/ => $"this.{p.PropName}?.Clear();",
                (PropertyTypeCategory.Reference, false)     /**/ => $"this.{p.PropName}.DeepReset(visited);",
                (PropertyTypeCategory.Reference, true)      /**/ => $"this.{p.PropName}?.DeepReset(visited);",
                (PropertyTypeCategory.Value, _)             /**/ => $"this.{p.PropName} = default!;",
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("    }");
    }

    #region Privatre Methods

    private bool TryGetDeepResetOverride(IPropertySymbol propSymbol, out string expression)
    {
        expression = string.Empty;

        var attr = propSymbol.GetAttributes()
            .FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, deepResetPropertyAttribute));

        if (attr is null || attr.ConstructorArguments.Length == 0)
            return false;

        var arg = attr.ConstructorArguments[0];

        // Sonderfall decimal: C#-Attribute erlauben nur double/int/float/long als Konstante
        if (propSymbol.Type.SpecialType == SpecialType.System_Decimal && arg.Value is double or int or long or float)
        {
            expression = $"{Convert.ToString(arg.Value, System.Globalization.CultureInfo.InvariantCulture)}m";
            return true;
        }

        // Wandelt das Konstruktor-Argument direkt in gültigen C#-Code um (z.B. "\"abc\"", "42", "true", "null", "(MyEnum)1")
        expression = arg.ToCSharpString();
        return true;
    }

    #endregion

}
