namespace DeepExtensions.SourceGenerators.Features;

internal class DeepDiffFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepDiffAttribute = null!;
    private readonly INamedTypeSymbol deepDiffIgnoreAttribute = null!;
    
    public DeepDiffFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepDiffAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDiffAttribute")!;
        deepDiffIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepDiffIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateToAll, FeatureType, deepDiffAttribute, deepDiffIgnoreAttribute);
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepDiffNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override string[] GetInterfaces(string className) => [$"IDeepDiff<{className}>"];

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        var modifier = cl.IsSealed ? "" : " virtual";

        using var _ = new Region(sb, FeatureName);
        sb.AppendLine(
            $$"""
            public IReadOnlyList<DeepDiffEntry> DeepDiff({{className}}? other)
            {
                var diffs = new List<DeepDiffEntry>();
                DeepDiff(other, diffs, string.Empty, new HashSet<ReferencePair>());
                return diffs;
            }

            public bool TryDeepDiff({{className}}? other, out IReadOnlyList<DeepDiffEntry> diffs)
            {
                var list = new List<DeepDiffEntry>();
                DeepDiff(other, list, string.Empty, new HashSet<ReferencePair>());
                diffs = list;
                return list.Count > 0;
            }

            public void DeepDiff({{className}}? other, List<DeepDiffEntry> diffs, string prefix = "", HashSet<ReferencePair>? visited = null)
            {
                if (ReferenceEquals(this, other)) return;
                if (other is null || other.GetType() != GetType())
                {
                    diffs.Add(new DeepDiffEntry(string.IsNullOrEmpty(prefix) ? "this" : prefix, this, other));
                    return;
                }
                if (visited is not null && !visited.Add(new ReferencePair(this, other))) return;

                DeepDiffInternal(other, diffs, prefix, visited);
            }
        """);

        if (hasLocalBaseClass && cl.BaseType is not null)
        {
            var baseClassName = cl.BaseType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
            sb.AppendLine(
                $$"""
                protected override void DeepDiffInternal({{baseClassName}} other, List<DeepDiffEntry> diffs, string prefix, HashSet<ReferencePair>? visited)
                {
                    if (other is {{className}} typedOther)
                    {
                        DeepDiffInternal(typedOther, diffs, prefix, visited);
                    }
                }

            """);
        }

        sb.AppendLine(
            $$"""
            protected{{modifier}} void DeepDiffInternal({{className}} other, List<DeepDiffEntry> diffs, string prefix, HashSet<ReferencePair>? visited)
            {
        """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        base.DeepDiffInternal(other, diffs, prefix, visited);");
        }

        foreach (var p in LoopOverProperties(cl, deepDiffIgnoreAttribute))
        {
            var pathVar = $"path_{p.PropName}";
            sb.AppendLine($"        var {pathVar} = string.IsNullOrEmpty(prefix) ? nameof({p.PropName}) : $\"{{prefix}}.{{nameof({p.PropName})}}\";");
            sb.Append("        ");
            sb.AppendLine((p.PropType, p.IsPropertyNullable) switch
            {
                (PropertyTypeCategory.Value, _)             /**/ => $"if (!Equals(this.{p.PropName}, other.{p.PropName})) diffs.Add(new DeepDiffEntry({pathVar}, this.{p.PropName}, other.{p.PropName}));",
                (PropertyTypeCategory.ValueArray, _)        /**/ => $"DeepDiffHelper.DiffValueItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar});",
                (PropertyTypeCategory.ValueList, _)         /**/ => $"DeepDiffHelper.DiffValueItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar});",

                (PropertyTypeCategory.Reference, false)     /**/ => $"this.{p.PropName}.DeepDiff(other.{p.PropName}, diffs, {pathVar}, visited);",
                (PropertyTypeCategory.Reference, true)      /**/ => $"DeepDiffHelper.DiffReference(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar}, visited);",
                (PropertyTypeCategory.ReferenceArray, _)    /**/ => $"DeepDiffHelper.DiffReferenceItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar}, visited);",
                (PropertyTypeCategory.ReferenceList, _)     /**/ => $"DeepDiffHelper.DiffReferenceItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar}, visited);",
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("    }");
    }

}
