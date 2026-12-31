using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions;

public static class DeepMergeHelper
{
    public static T? MergeReference<T>(T? target, T? source, bool ignoreNulls, HashSet<object>? visited) where T : class, IDeepMerge<T>, new()
    {
        if (ReferenceEquals(target, source)) return target;

        if (source is null)
        {
            return ignoreNulls ? target : null;
        }

        if (target is null)
        {
            var copy = new T();
            copy.DeepMerge(source, ignoreNulls, visited);
            return copy;
        }

        target.DeepMerge(source, ignoreNulls, visited);
        return target;
    }

    public static void MergeReferenceItems<T>(
        IList<T>? target,
        IReadOnlyList<T>? source,
        bool ignoreNulls,
        HashSet<object>? visited) where T : class, IDeepMerge<T>, new()
    {
        if (target is null || ReferenceEquals(target, source)) return;

        if (source is null)
        {
            if (!ignoreNulls) target.Clear();
            return;
        }

        int minCount = Math.Min(target.Count, source.Count);
        for (int i = 0; i < minCount; i++)
        {
            target[i] = MergeReference(target[i], source[i], ignoreNulls, visited)!;
        }

        for (int i = minCount; i < source.Count; i++)
        {
            var item = source[i] is null ? null! : MergeReference(null, source[i], ignoreNulls, visited)!;
            target.Add(item);
        }

        for (int i = target.Count - 1; i >= source.Count; i--)
        {
            target.RemoveAt(i);
        }
    }

    public static T[]? MergeReferenceArray<T>(
        T[]? target,
        T[]? source,
        bool ignoreNulls,
        HashSet<object>? visited) where T : class, IDeepMerge<T>, new()
    {
        if (ReferenceEquals(target, source)) return target;
        if (source is null) return ignoreNulls ? target : null;

        var result = new T[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            var existing = (target is not null && i < target.Length) ? target[i] : null;
            result[i] = MergeReference(existing, source[i], ignoreNulls, visited)!;
        }
        return result;
    }

    public static void MergeValueItems<T>(
        IList<T>? target,
        IReadOnlyList<T>? source,
        bool ignoreNulls)
    {
        if (target is null || ReferenceEquals(target, source)) return;

        if (source is null)
        {
            if (!ignoreNulls) target.Clear();
            return;
        }

        int minCount = Math.Min(target.Count, source.Count);
        for (int i = 0; i < minCount; i++)
        {
            if ((!ignoreNulls || source[i] is not null) && !Equals(target[i], source[i]))
            {
                target[i] = source[i];
            }
        }

        for (int i = minCount; i < source.Count; i++)
        {
            target.Add(source[i]);
        }

        for (int i = target.Count - 1; i >= source.Count; i--)
        {
            target.RemoveAt(i);
        }
    }
}
