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

    public override void CollectClasses(List<INamedTypeSymbol> allClasses, Dictionary<INamedTypeSymbol, GenData> classCollection)
    {
        ClassCollector.Collect(allClasses, classCollection, Propagate.PropagateToAll, FeatureType, deepLogAttribute, deepLogIgnoreAttribute);
    }

    public override bool CheckForErrorsAndWarnings(INamedTypeSymbol cl, GenData data)
    {
        if (!IsPartial(cl))
        {   
            var location = cl.Locations.FirstOrDefault() ?? Location.None;
            Context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.DeepLogNoPartialModifieryError, location, cl.ToDisplayString()));
            return false;
        }
        return true;
    }

    public override string[] GetUsings() => [ "System.Text", "System.Collections.Generic" ];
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
                    string pad = new string(' ', indent * 2);
                    if (!visited.Add(this))
                    {
                        sb.AppendLine($"{pad}  {{{className}}} (Cyclic Reference)");
                        return;
                    }

                    sb.AppendLine($"{pad}{{{className}}}: {{");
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
                sb.AppendLine($"        sb.AppendLine($\"{{pad}}  {p.PropName} = ******\");");
            }
            else
            {
                sb.AppendLine($"        // {p.PropName} {p.PropType}");
                switch (p.PropType)
                {
                case TypeClass.Value:
                    sb.AppendLine($"        sb.AppendLine($\"{{pad}}  {p.PropName} = {{{p.PropName}.ToString()}}\");");
                    break;
                case TypeClass.Reference:
                    sb.AppendLine($"        {p.PropName}.AppendDeepLog(sb, indent + 1, visited);");
                    break;
                case TypeClass.NullableReference:
                    sb.AppendLine($"        {p.PropName}?.AppendDeepLog(sb, indent + 1, visited);");
                    break;
                case TypeClass.ReferenceArray:
                case TypeClass.ReferenceList:
                    sb.AppendLine($"        sb.AppendLine($\"{{pad}}  {p.PropName} [\");");
                    sb.AppendLine($"        foreach (var item in {p.PropName})");
                    sb.AppendLine($"        {{");
                    sb.AppendLine($"            item.AppendDeepLog(sb, indent + 1, visited);");
                    sb.AppendLine($"        }}");
                    sb.AppendLine($"        sb.Append($\"{{pad}}  ]\");"); 
                    break;
                case TypeClass.ValueArray:
                case TypeClass.ValueList:
                    sb.AppendLine($"        sb.AppendLine($\"{{pad}}  {p.PropName} [\");");
                    sb.AppendLine($"        foreach (var item in {p.PropName})");
                    sb.AppendLine($"        {{");
                    sb.AppendLine($"            sb.AppendLine($\"{{pad}}  {{item.ToString()}},\");");
                    sb.AppendLine($"        }}");
                    sb.AppendLine($"        sb.Append($\"{{pad}}  ]\");");
                    break;
                default:
                    sb.AppendLine($"        sb.Append($\"{{pad}}  {p.PropName} = TODO {p.PropType}\");");
                    break;
                }
            }

            //sb.Append($"        sb.Append($\"{{pad}}  {p.PropName} = \");");


            // 1. Nullable<T> entpacken (z. B. int?, DateTime?, MyEnum?)
            //if (p.Prop.Type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
            //{
            //    sb.AppendLine($"sb.AppendLine({p.PropName}.ToString());
            //    type = nullable.TypeArguments[0];
            //}
            //else 
            //if (p.Prop.Type.SpecialType == SpecialType.System_String || p.Prop.Type.IsValueType)
            //{
            //    sb.AppendLine($"        sb.Append($\"{{pad}}  {p.PropName} = {{{p.PropName}.ToString()}});");
            //}
            //else if (p.Prop.Type.i.IsReferenceType)
            //{ 
            //}
            //else if (p.Prop.Type.IsReferenceType)
            //{
            //    sb.AppendLine($"        {p.PropName}?.AppendDeepLog(sb, indent + 1, visited);");
            //}
            //else
            //{ 
            //    sb.AppendLine($"        sb.Append($\"{{pad}}  {p.PropName} = TODO;\"");
            //}
        }
        //sb.AppendLine($"        sb.Append($\"{{pad}}}}}}\"");
        sb.AppendLine("    }");
    }
}
