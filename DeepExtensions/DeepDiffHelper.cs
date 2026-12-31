using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions;

public static class DeepDiffHelper
{
    public static void DiffValueItems<T>(IList<T>? list1, IList<T>? list2, List<DeepDiffEntry> diffs, string prefix)
    {
        if (ReferenceEquals(list1, list2)) return;
        if (list1 is null || list2 is null)
        {
            diffs.Add(new DeepDiffEntry(prefix, list1, list2));
            return;
        }

        int minCount = Math.Min(list1.Count, list2.Count);
        for (int i = 0; i < minCount; i++)
        {
            if (!Equals(list1[i], list2[i]))
            {
                diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", list1[i], list2[i]));
            }
        }

        for (int i = minCount; i < list1.Count; i++)
        {
            diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", list1[i], null));
        }

        for (int i = minCount; i < list2.Count; i++)
        {
            diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", null, list2[i]));
        }
    }

    public static void DiffReference<T>(T? obj1, T? obj2, List<DeepDiffEntry> diffs, string prefix, HashSet<ReferencePair>? visited = null)
        where T : class, IDeepDiff<T>
    {
        if (ReferenceEquals(obj1, obj2)) return;
        if (obj1 is null || obj2 is null)
        {
            diffs.Add(new DeepDiffEntry(prefix, obj1, obj2));
            return;
        }

        obj1.DeepDiff(obj2, diffs, prefix, visited);
    }

    public static void DiffReferenceItems<T>(IList<T>? list1, IList<T>? list2, List<DeepDiffEntry> diffs, string prefix, HashSet<ReferencePair>? visited = null)
        where T : class, IDeepDiff<T>
    {
        if (ReferenceEquals(list1, list2)) return;
        if (list1 is null || list2 is null)
        {
            diffs.Add(new DeepDiffEntry(prefix, list1, list2));
            return;
        }

        int minCount = Math.Min(list1.Count, list2.Count);
        for (int i = 0; i < minCount; i++)
        {
            DiffReference(list1[i], list2[i], diffs, $"{prefix}[{i}]", visited);
        }

        for (int i = minCount; i < list1.Count; i++)
        {
            diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", list1[i], null));
        }

        for (int i = minCount; i < list2.Count; i++)
        {
            diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", null, list2[i]));
        }
    }

    //public static void DiffReference<T>(
    //   T? left,
    //   T? right,
    //   List<DeepDiffEntry> diffs,
    //   string prefix,
    //   HashSet<ReferencePair>? visited) where T : class, IDeepDiff<T>
    //{
    //    if (ReferenceEquals(left, right)) return;

    //    if (left is null || right is null)
    //    {
    //        diffs.Add(new DeepDiffEntry(prefix, left, right));
    //        return;
    //    }

    //    left.DeepDiff(right, diffs, prefix, visited);
    //}

    //public static void DiffReferenceItems<T>(
    //    IReadOnlyList<T>? left,
    //    IReadOnlyList<T>? right,
    //    List<DeepDiffEntry> diffs,
    //    string prefix,
    //    HashSet<ReferencePair>? visited) where T : class, IDeepDiff<T>
    //{
    //    if (ReferenceEquals(left, right)) return;

    //    if (left is null || right is null)
    //    {
    //        diffs.Add(new DeepDiffEntry(prefix, left, right));
    //        return;
    //    }

    //    int minCount = Math.Min(left.Count, right.Count);
    //    for (int i = 0; i < minCount; i++)
    //    {
    //        DiffReference(left[i], right[i], diffs, $"{prefix}[{i}]", visited);
    //    }

    //    // Überzählige Elemente in left
    //    for (int i = minCount; i < left.Count; i++)
    //    {
    //        diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", left[i], null));
    //    }

    //    // Überzählige Elemente in right
    //    for (int i = minCount; i < right.Count; i++)
    //    {
    //        diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", null, right[i]));
    //    }
    //}
}
