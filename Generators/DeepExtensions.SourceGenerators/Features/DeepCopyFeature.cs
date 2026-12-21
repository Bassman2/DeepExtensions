namespace DeepExtensions.SourceGenerators.Features;

internal class DeepCopyFeature : DeepFeatureBase
{
    public INamedTypeSymbol DeepCopyAttribute = null!;
    public INamedTypeSymbol DeepCopyIgnoreAttribute = null!;

    public DeepCopyFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        DeepCopyAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepCopyAttribute")!;
        DeepCopyIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepCopyIgnoreAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
    {
        foreach (var cl in allClasses.Where(cl => cl.GetAttributes().Any(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, DeepCopyAttribute))))
        {
            // recursive over all base and property classes
            RecursiveScan(classCollection, cl, DeepCopyIgnoreAttribute, DeepFeatureTypes.Copy);
        }
    }
    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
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
        using var _ = new Region(sb, FeatureName);
        sb.Append(
            $$"""
                public{{(hasLocalBaseClass ? " new" : "")}} {{className}} DeepCopy()
                {
                    return DeepCopy(new Dictionary<object, object>(ReferenceEqualityComparer.Instance));
                }

                public{{(hasLocalBaseClass ? " new" : "")}} {{className}} DeepCopy(Dictionary<object, object>? visited)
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

                protected void DeepCopyTo({{className}} target, Dictionary<object, object> visited)
                {

            """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        base.DeepCopyTo(target, visited);");
        }

        foreach (var p in LoopOverProperties(cl, DeepCopyIgnoreAttribute))
        {
            sb.Append("        ");
            sb.AppendLine(p.PropType switch
            {
                TypeClass.ReferenceArray    /**/ => $"target.{p.PropName} = DeepComparer.CopyItems(this.{p.PropName});",
                TypeClass.ValueArray        /**/ => $"target.{p.PropName} = [.. this.{p.PropName}];",
                TypeClass.ReferenceList     /**/ => $"target.{p.PropName} = [.. DeepComparer.CopyItems(this.{p.PropName})];",
                TypeClass.ValueList         /**/ => $"target.{p.PropName} = [.. this.{p.PropName}];",
                TypeClass.Reference         /**/ => $"target.{p.PropName} = this.{p.PropName}.DeepCopy(visited);",
                TypeClass.NullableReference /**/ => $"target.{p.PropName} = this.{p.PropName}?.DeepCopy(visited);",
                TypeClass.Value             /**/ => $"target.{p.PropName} = this.{p.PropName};",
                _ => $"#warning Unknown type for property {p.PropName}, manual handling may be required."
            });
        }

        sb.AppendLine("    }");
    }
}
