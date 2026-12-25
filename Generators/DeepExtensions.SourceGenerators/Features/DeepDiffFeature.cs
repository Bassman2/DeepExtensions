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
        using var _ = new Region(sb, FeatureName);
        sb.Append(
            $$"""
            public{{(hasLocalBaseClass ? " new" : "")}} IReadOnlyList<DeepDiffEntry> DeepDiff({{className}}? other)
            {
                var diffs = new List<DeepDiffEntry>();
                DeepDiff(other, diffs, string.Empty, new HashSet<object>(ReferenceEqualityComparer.Instance));
                return diffs;
            }

            public{{(hasLocalBaseClass ? " new" : "")}} bool TryDeepDiff({{className}}? other, out IReadOnlyList<DeepDiffEntry> diffs)
            {
                var list = new List<DeepDiffEntry>();
                DeepDiff(other, list, string.Empty, new HashSet<object>(ReferenceEqualityComparer.Instance));
                diffs = list;
                return list.Count > 0;
            }

            public{{(hasLocalBaseClass ? " new" : "")}} void DeepDiff({{className}}? other, List<DeepDiffEntry> diffs, string prefix = "", HashSet<object>? visited = null)
            {
                if (ReferenceEquals(this, other)) return;
                if (other is null)
                {
                    diffs.Add(new DeepDiffEntry(string.IsNullOrEmpty(prefix) ? "this" : prefix, this, null));
                    return;
                }
                if (visited is not null && !visited.Add(this)) return;

                DeepDiffInternal(other, diffs, prefix, visited);
            }

            protected void DeepDiffInternal({{className}} other, List<DeepDiffEntry> diffs, string prefix, HashSet<object>? visited)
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
            sb.AppendLine(p.PropType switch
            {
                PropertyTypeCategory.ReferenceArray    /**/ => $"DeepComparer.DiffReferenceItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar}, visited);",
                PropertyTypeCategory.ValueArray        /**/ => $"DeepComparer.DiffValueItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar});",
                PropertyTypeCategory.ReferenceList     /**/ => $"DeepComparer.DiffReferenceItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar}, visited);",
                PropertyTypeCategory.ValueList         /**/ => $"DeepComparer.DiffValueItems(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar});",
                PropertyTypeCategory.Reference         /**/ => $"this.{p.PropName}.DeepDiff(other.{p.PropName}, diffs, {pathVar}, visited);",
                PropertyTypeCategory.NullableReference /**/ => $"DeepComparer.DiffReference(this.{p.PropName}, other.{p.PropName}, diffs, {pathVar}, visited);",
                PropertyTypeCategory.Value             /**/ => $"if (!Equals(this.{p.PropName}, other.{p.PropName})) diffs.Add(new DeepDiffEntry({pathVar}, this.{p.PropName}, other.{p.PropName}));",
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("    }");
    }

}
