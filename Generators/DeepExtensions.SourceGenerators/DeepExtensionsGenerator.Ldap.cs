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
            """);
    }

    private void AppendDeepLdap(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {
        sb.Append(
            $$"""
                #region Deep Copy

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
    }

    private void AppendDeepLdapExtensions(StringBuilder sb, INamedTypeSymbol cl, string className, bool hasLocalBaseClass)
    {

        sb.Append(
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
