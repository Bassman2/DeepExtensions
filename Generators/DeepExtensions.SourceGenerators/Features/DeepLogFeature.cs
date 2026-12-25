using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions.SourceGenerators.Features;

internal class DeepLogFeature : DeepFeatureBase
{
    private readonly INamedTypeSymbol deepLogAttribute;
    private readonly INamedTypeSymbol deepLogIgnoreAttribute;
    private readonly INamedTypeSymbol deepLogMaskAttribute;

    public DeepLogFeature(GeneratorContext context, string featureName, DeepFeatureTypes featureType) : base(context, featureName, featureType)
    {
        deepLogAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepLogAttribute")!;
        deepLogIgnoreAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepLogIgnoreAttribute")!;
        deepLogMaskAttribute = Compilation.GetTypeByMetadataName("DeepExtensions.DeepLogMaskAttribute")!;
    }

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, ClassData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateToAll, FeatureType, deepLogAttribute, deepLogIgnoreAttribute);
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, ClassData data)
    {
        if (!IsPartial(cl))
        {   
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepLogNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override string[] GetUsings() => [ "System.Text", "System.Collections.Generic", "System.Globalization" ];
    public override string[] GetInterfaces(string className) => [ "IDeepLog" ];

    public override void CreateBody(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        using var _ = new Region(sb, FeatureName);

        string methodModifier = hasLocalBaseClass ? " new" : "";
        sb.AppendLine(
            $$$"""
                public{{{methodModifier}}} string ToDeepLog()
                {
                    var sb = new StringBuilder();
                    AppendDeepLog(sb, 0, new HashSet<object>(ReferenceEqualityComparer.Instance));
                    return sb.ToString();
                }

                public{{{methodModifier}}} void AppendDeepLog(StringBuilder sb, int indent, HashSet<object> visited)
                {
                    if (!visited.Add(this))
                    {
                        sb.Append(' ', indent * 2).AppendLine($"{{{className}}} (Cyclic Reference)");
                        return;
                    }

                    sb.Append(' ', indent * 2).AppendLine($"{{{className}}} {{");
            """);

        if (hasLocalBaseClass)
        {
            sb.AppendLine("        base.AppendDeepLog(sb, indent + 1, visited);   // base ");
        }

        foreach (var p in LoopOverProperties(cl, deepLogIgnoreAttribute))
        {
            if (HasAttribute(p.Prop, deepLogMaskAttribute))
            {
                sb.AppendLine($"        // {p.PropName} Masked");
                sb.AppendLine($"        sb.Append(' ', indent * 2).AppendLine($\"  {p.PropName} = ******\");");
            }
            else
            {
                sb.AppendLine($"        // {p.PropName} {p.PropType}");
                switch ((p.PropType, p.IsPropertyNullable))
                {
                case (PropertyTypeCategory.Value, _):
                    sb.AppendLine($"        sb.Append(' ', indent * 2).AppendLine(CultureInfo.InvariantCulture, $\"  {p.PropName} = {{{p.PropName}}}\");");
                    break;
                case (PropertyTypeCategory.Reference, false):
                    sb.AppendLine($"        {p.PropName}.AppendDeepLog(sb, indent + 1, visited);");
                    break;
                case (PropertyTypeCategory.Reference, true):
                    sb.AppendLine($"        {p.PropName}?.AppendDeepLog(sb, indent + 1, visited);");
                    break;
                case (PropertyTypeCategory.ReferenceArray, _):
                case (PropertyTypeCategory.ReferenceList, _):
                    sb.AppendLine($"        sb.Append(' ', indent * 2).AppendLine($\"  {p.PropName} [\");");
                    sb.AppendLine($"        foreach (var item in {p.PropName})");
                    sb.AppendLine($"        {{");
                    sb.AppendLine($"            item.AppendDeepLog(sb, indent + 2, visited);");
                    sb.AppendLine($"        }}");
                    sb.AppendLine($"        sb.Append(' ', indent * 2).AppendLine($\"  ]\");"); 
                    break;
                case (PropertyTypeCategory.ValueArray, _):
                case (PropertyTypeCategory.ValueList, _):
                    sb.AppendLine($"        sb.Append(' ', indent * 2).AppendLine($\"  {p.PropName} [\");");
                    sb.AppendLine($"        foreach (var item in {p.PropName})");
                    sb.AppendLine($"        {{");
                    sb.AppendLine($"            sb.Append(' ', indent * 2).AppendLine(CultureInfo.InvariantCulture, $\"  {{item}},\");");
                    sb.AppendLine($"        }}");
                    sb.AppendLine($"        sb.Append(' ', indent * 2).AppendLine($\"  ]\");");
                    break;
                default:
                    sb.AppendLine($"        sb.Append(' ', indent * 2).AppendLine($\"  {p.PropName} = TODO {p.PropType}\");");
                    break;
                }
            }
        }
        sb.AppendLine("        sb.Append(' ', indent * 2).AppendLine(\"}\");");
        sb.AppendLine("    }");
    }
}
