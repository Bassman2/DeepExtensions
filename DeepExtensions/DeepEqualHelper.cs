using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions;

public static class DeepEqualHelper
{
    public static bool CompareItems<T>(T?[]? list1, T?[]? list2, HashSet<ReferencePair>? visited = null) where T : IDeepEqual<T>
    {
        if (ReferenceEquals(list1, list2)) return true;
        if (list1 is null || list2 is null) return false;
        if (list1.Length != list2.Length) return false;

        for (int i = 0; i < list1.Length; i++)
        {
            var a = list1[i];
            var b = list2[i];
            if (a is null && b is null) continue;
            if (a is null || b is null) return false;

            if (!a.IsDeepEqual(b, visited)) return false;
        }
        return true;
    }

    public static bool CompareItems<T>(IList<T?>? list1, IList<T?>? list2, HashSet<ReferencePair>? visited = null) where T : IDeepEqual<T>
    {
        if (ReferenceEquals(list1, list2)) return true;
        if (list1 is null || list2 is null) return false;
        if (list1.Count != list2.Count) return false;

        for (int i = 0; i < list1.Count; i++)
        {
            var a = list1[i];
            var b = list2[i];
            if (a is null && b is null) continue;
            if (a is null || b is null) return false;

            if (!a.IsDeepEqual(b, visited)) return false;
        }
        return true;
    }
}
