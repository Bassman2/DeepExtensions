namespace DeepExtensions.SourceGenerators.Features;

internal class DeepCopyFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepCopyAttribute;
    private readonly INamedTypeSymbol deepCopyIgnoreAttribute;

    public DeepCopyFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepCopyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepCopyAttribute")!;
        deepCopyIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepCopyIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateToAll, FeatureType, deepCopyAttribute, deepCopyIgnoreAttribute);
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepCopyNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override string[] GetInterfaces(string className) => [$"IDeepCopy<{className}>"];

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        var modifier = hasLocalBaseClass ? " override" : (cl.IsSealed ? "" : " virtual");

        using var _ = new Region(sb, FeatureName);
        sb.Append(
            $$"""
                public{{modifier}} {{className}} DeepCopy()
                {
                    return DeepCopy(new Dictionary<object, object>(ReferenceEqualityComparer.Instance));
                }

                public{{modifier}} {{className}} DeepCopy(Dictionary<object, object>? visited)
                {
                    if (visited is not null && visited.TryGetValue(this, out var existing))
                    {
                        return ({{className}})existing;
                    }
                    var copy = new {{className}}();
                    if (visited is not null)
                    {
                        visited[this] = copy;
                    }
                    DeepCopyTo(copy, visited);
                    return copy;
                }

                protected void DeepCopyTo({{className}} target, Dictionary<object, object>? visited)
                {

            """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        base.DeepCopyTo(target, visited);");
        }

        foreach (var p in LoopOverProperties(cl, deepCopyIgnoreAttribute))
        {
            sb.Append("        ");
            sb.AppendLine((p.PropType, p.IsPropertyNullable) switch
            {
                (PropertyTypeCategory.Value, _)             /**/ => $"target.{p.PropName} = this.{p.PropName};",
                (PropertyTypeCategory.ValueArray, false)    /**/ => $"target.{p.PropName} = this.{p.PropName} is null ? null! : [.. this.{p.PropName}];",
                (PropertyTypeCategory.ValueArray, true)     /**/ => $"target.{p.PropName} = this.{p.PropName} is null ? null : [.. this.{p.PropName}];",
                (PropertyTypeCategory.ValueList, false)     /**/ => $"target.{p.PropName} = this.{p.PropName} is null ? null! : [.. this.{p.PropName}];",
                (PropertyTypeCategory.ValueList, true)      /**/ => $"target.{p.PropName} = this.{p.PropName} is null ? null : [.. this.{p.PropName}];",

                (PropertyTypeCategory.Reference, false)     /**/ => $"target.{p.PropName} = this.{p.PropName}?.DeepCopy(visited)!;",
                (PropertyTypeCategory.Reference, true)      /**/ => $"target.{p.PropName} = this.{p.PropName}?.DeepCopy(visited);",
                (PropertyTypeCategory.ReferenceArray, false)/**/ => $"target.{p.PropName} = DeepCopyHelper.CopyItems(this.{p.PropName}, visited)!;",
                (PropertyTypeCategory.ReferenceArray, true) /**/ => $"target.{p.PropName} = DeepCopyHelper.CopyItems(this.{p.PropName}, visited);",
                (PropertyTypeCategory.ReferenceList, false) /**/ => $"target.{p.PropName} = DeepCopyHelper.CopyItems(this.{p.PropName}, visited)!;",
                (PropertyTypeCategory.ReferenceList, true)  /**/ => $"target.{p.PropName} = DeepCopyHelper.CopyItems(this.{p.PropName}, visited);",

                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("    }");
    }
}
