namespace DeepExtensions.SourceGenerators.Features;

internal class DeepEqualFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepEqualAttribute;
    private readonly INamedTypeSymbol deepEqualIgnoreAttribute;

    public DeepEqualFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepEqualAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepEqualAttribute")!;
        deepEqualIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepEqualIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateToAll, FeatureType, deepEqualAttribute, deepEqualIgnoreAttribute);

        //foreach (var cl in allClasses.Where(cl => cl.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, DeepEqualAttribute))))
        //{
        //    // recursive over all base and property classes
        //    RecursiveScan(classCollection, cl, DeepEqualIgnoreAttribute, DeepFeatureTypes.Equal);
        //}
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepEqualNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override string[] GetInterfaces(string className) => [$"IDeepEqual<{className}>"];


    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        using var _ = new Region(sb, FeatureName);
        sb.AppendLine(
            $$"""
                public bool IsDeepEqual({{cl.Name}}? other) 
                    => IsDeepEqual(other, new HashSet<ReferencePair>());

                public bool IsDeepEqual({{cl.Name}}? other, HashSet<ReferencePair>? visited)
                {
                    if (ReferenceEquals(this, other)) return true;
                    if (other is null) return false;

                    if (visited is not null && !visited.Add(new ReferencePair(this, other)))
                        return true;

                    return IsDeepEqualCore(other, visited);
                }

                protected bool IsDeepEqualCore({{cl.Name}}? other, HashSet<ReferencePair>? visited)
                {           
                    return 
                        other is not null &&
            """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine($"            base.IsDeepEqualCore(other, visited) &&");
        }

        foreach (var p in LoopOverProperties(cl, deepEqualIgnoreAttribute))
        {
            sb.Append("            ");
            sb.AppendLine(p.PropType switch
            {
                TypeClass.ReferenceArray    /**/ => $"DeepComparer.CompareItems({p.PropName}, other.{p.PropName}) &&",
                TypeClass.ValueArray        /**/ => $"{p.PropName}.SequenceEqual(other.{p.PropName}) &&",
                TypeClass.ReferenceList     /**/ => $"DeepComparer.CompareItems({p.PropName}, other.{p.PropName}) &&",
                TypeClass.ValueList         /**/ => $"{p.PropName}.SequenceEqual(other.{p.PropName}) &&",
                TypeClass.Reference         /**/ => $"{p.PropName}.IsDeepEqual(other.{p.PropName}) &&",
                TypeClass.NullableReference /**/ => $"({p.PropName} is null ? other.{p.PropName} is null : {p.PropName}.IsDeepEqual(other.{p.PropName})) &&",
                TypeClass.Value             /**/ => $"{p.PropName} == other.{p.PropName} &&",
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine(
            """
                        true;
                }
            """);
    }
}
