using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions.SourceGenerators;

internal readonly ref struct Region //class Region : IDisposable
{
    private readonly StringBuilder sb;
    private readonly string regionName;

    public Region(StringBuilder sb, string regionName)
    {
        this.sb = sb;
        this.regionName = regionName;
        sb.AppendLine();
        sb.AppendLine($"    #region {regionName}");
        sb.AppendLine();
    }

    public void Dispose()
    {
        sb.AppendLine();
        sb.AppendLine($"    #endregion {regionName}");
        sb.AppendLine();
    }
}
