namespace DeepExtensions.SourceGenerators.Features;

internal class DeepPatchFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepPatchAttribute = null!;
    private readonly INamedTypeSymbol deepPatchIgnoreAttribute = null!;

    public DeepPatchFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepPatchAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepPatchAttribute")!;
        deepPatchIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepPatchIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateClassOnly, FeatureType, deepPatchAttribute, deepPatchIgnoreAttribute);
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
    {
        if (!IsPartial(cl))
        {
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepPatchNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        using var _ = new Region(sb, FeatureName);
        sb.Append(
            $$"""
            public{{(hasLocalBaseClass ? " new" : "")}} bool DeepPatch({{className}}? source)
            {
                return DeepPatch(source, new HashSet<object>(ReferenceEqualityComparer.Instance));
            }

            public{{(hasLocalBaseClass ? " new" : "")}} bool DeepPatch({{className}}? source, HashSet<object>? visited)
            {
                if (source is null || ReferenceEquals(this, source))
                    return false;

                if (visited is not null && !visited.Add(source))
                    return false;

                return DeepPatchInternal(source, visited);
            }

            protected bool DeepPatchInternal({{className}} source, HashSet<object>? visited)
            {
                bool changed = false;

        """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        if (base.DeepPatchInternal(source, visited)) changed = true;");
        }

        foreach (var p in LoopOverProperties(cl, deepPatchIgnoreAttribute))
        {
            var propTypeName = p.Prop.Type.WithNullableAnnotation(NullableAnnotation.NotAnnotated).ToDisplayString();

            sb.Append("        ");
            sb.AppendLine((p.PropType, p.IsPropertyNullable) switch
            {
                (PropertyTypeCategory.ReferenceArray, _)    /**/ => $"if (!DeepComparer.SequenceEqual(this.{p.PropName}, source.{p.PropName})) {{ this.{p.PropName} = DeepComparer.CopyItems(source.{p.PropName}); changed = true; }}",
                (PropertyTypeCategory.ValueArray, _)        /**/ => $"if (!DeepComparer.SequenceEqual(this.{p.PropName}, source.{p.PropName})) {{ this.{p.PropName} = [.. source.{p.PropName}]; changed = true; }}",
                (PropertyTypeCategory.ReferenceList, _)     /**/ => $"if (DeepComparer.PatchReferenceItems(this.{p.PropName}, source.{p.PropName}, static () => new(), visited)) changed = true;",
                (PropertyTypeCategory.ValueList, _)         /**/ => $"if (DeepComparer.PatchValueItems(this.{p.PropName}, source.{p.PropName})) changed = true;",
                (PropertyTypeCategory.Reference, false)     /**/ => $"if (this.{p.PropName}.DeepPatch(source.{p.PropName}, visited)) changed = true;",
                (PropertyTypeCategory.Reference, true)      /**/ => $"if (DeepComparer.PatchReference(this.{p.PropName}, source.{p.PropName}, val => this.{p.PropName} = val, static () => new {propTypeName}(), visited)) changed = true;",
                (PropertyTypeCategory.Value, _)             /**/ => $"if (!Equals(this.{p.PropName}, source.{p.PropName})) {{ this.{p.PropName} = source.{p.PropName}; changed = true; }}",
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("        return changed;");
        sb.AppendLine("    }");
    }
}
