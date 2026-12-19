namespace DeepExtensions.SourceGenerators;

partial class DeepExtensionsGenerator
{
    private void AppendDeepLdapUsings(StringBuilder sb)
    {
        sb.AppendLine(
            $$"""
            using System.Collections.Generic;
            using System.Configuration;
            using System.Text;
            using System.Xml.Linq;
            using System.Runtime.CompilerServices;
            using System.DirectoryServices.Protocols;
            """);
    }

    private void AppendDeepLdap(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        List<string> ldapAttributesList = [];

        foreach (var p in LoopOverProperties(cl, DeepLdapIgnoreAttribute))
        {
            string propertyName = p.PropName;
            string adName = GetAttributeStringValue(p.Prop, DeepLdapPropertyAttribute) ?? propertyName;
            ldapAttributesList.Add(adName);
        }
        string ldapAttributes = string.Join(", ", ldapAttributesList.Select(c => $"\"{c}\""));

        sb.Append(
            $$"""
                #region Deep Ldap

                public static readonly string[] LdapAttributes = [ {{ldapAttributes}} ];  

                public static {{className}} FromSearchResultEntry(SearchResultEntry entry)
                {
                    if (entry is null) throw new ArgumentNullException(nameof(entry));

                    var result = new {{className}}()
                    {
                        DistinguishedName = entry.DistinguishedName ?? string.Empty
                    };

                    foreach (DirectoryAttribute attr in entry.Attributes.Values)
                    {
                        if (attr.Count == 0) continue;

                        switch (attr.Name.ToLowerInvariant())
                        {

            """);

        foreach (var p in LoopOverProperties(cl, DeepLdapIgnoreAttribute))
        {
            string propertyName = p.PropName;
            string adName = GetAttributeStringValue(p.Prop, DeepLdapPropertyAttribute) ?? propertyName;
            string fullTypeName = p.Prop.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);


            sb.AppendLine($"            case \"{adName.ToLowerInvariant()}\":");

            switch (fullTypeName)
            {
            //case "int":
            //    sb.AppendLine($"                result.{propertyName} = record.GetInt32(i);");
            //    break;
            case "string":
                sb.AppendLine($"                result.{propertyName} = attr[0]?.ToString() ?? string.Empty;");
                break;
            //case "long":
            //    sb.AppendLine($"                result.{propertyName} = record.GetInt64(i);");
            //    break;
            //case "bool":
            //    sb.AppendLine($"                result.{propertyName} = record.GetBoolean(i);");
            //    break;
            case "System.Guid":
                sb.AppendLine($"                if (attr[0] is byte[] guidBytes && guidBytes.Length == 16) result.ObjectGUID = new Guid(guidBytes);");
                break;
            //case "System.DateTime":
            //    sb.AppendLine($"                result.{propertyName} = record.GetDateTime(i);");
            //    break;
            default:
                sb.AppendLine($"                // TODO: Handle type {fullTypeName}");
                break;
            }

            sb.AppendLine($"                break;");
        }
        sb.AppendLine(
            $$"""
                        }
                    }
                    return result;
                }

                #endregion

            """);
    }


    //public static LdapGroup FromSearchResultEntry(SearchResultEntry entry)
    //{
    //    if (entry is null) throw new ArgumentNullException(nameof(entry));

    //    var result = new LdapGroup
    //    {
    //        DistinguishedName = entry.DistinguishedName ?? string.Empty
    //    };

    //    foreach (DirectoryAttribute attr in entry.Attributes.Values)
    //    {
    //        if (attr.Count == 0) continue;

    //        switch (attr.Name.ToLowerInvariant())
    //        {
    //        case "objectguid":
    //            if (attr[0] is byte[] guidBytes && guidBytes.Length == 16)
    //                result.ObjectGUID = new Guid(guidBytes);
    //            break;

    //        case "cn":
    //            result.Name = attr[0]?.ToString() ?? string.Empty;
    //            break;

    //        case "displayname":
    //            result.DisplayName = attr[0]?.ToString();
    //            break;

    //        case "description":
    //            result.Description = attr[0]?.ToString();
    //            break;

    //        case "samaccountname":
    //            result.SAMAccountName = attr[0]?.ToString();
    //            break;

    //        case "mail":
    //            result.Mail = attr[0]?.ToString();
    //            break;

    //        case "grouptype":
    //            if (int.TryParse(attr[0]?.ToString(), out var groupType))
    //                result.IsSecurityGroup = ConvertIsSecurityGroup(groupType);
    //            break;
    //        }
    //    }
    //    return result;
    //}

    private void AppendDeepLdapExtensions(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {

        sb.AppendLine(
            $$"""
            public static class {{className}}LdapExtensions
            {
                public static {{className}} To{{className}}(this SearchResultEntry entry)
                {
                    return {{className}}.FromSearchResultEntry(entry);
                }

                public static async IAsyncEnumerable<{{className}}> To{{className}}Async(this DbDataReader reader, [EnumeratorCancellation] CancellationToken cancellationToken = default)
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        yield return {{className}}.FromDataRecord(reader);
                    }
                }
            }
            """);
    }
}
