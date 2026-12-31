using System;
using System.Collections.Generic;

namespace DeepExtensions
{
    public static class DeepComparer
    {
        //public static bool CompareItems<T>(T[] list1, T[] list2) where T : IDeepEqual<T>
        //{
        //    if (list1 is null || list2 is null) return false;
        //    if (list1.Length != list2.Length) return false;
        //    for (int i = 0; i < list1.Length; i++)
        //    {
        //        var a = list1[i];
        //        var b = list2[i];
        //        if (a == null && b == null) continue;
        //        if (a == null || b == null) return false;

        //        if (!a.IsDeepEqual(b)) return false;
        //    }
        //    return true;
        //}

        //public static bool CompareItems<T>(IList<T> list1, IList<T> list2) where T : IDeepEqual<T>
        //{
        //    if (list1 is null || list2 is null) return false;
        //    if (list1.Count != list2.Count) return false;
        //    for (int i = 0; i < list1.Count; i++)
        //    {
        //        var a = list1[i];
        //        var b = list2[i];
        //        if (a == null && b == null) continue;
        //        if (a == null || b == null) return false;

        //        if (!a.IsDeepEqual(b)) return false;
        //    }
        //    return true;
        //}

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

        //public static T[] CopyItems<T>(T[] array) where T : IDeepCopy<T>
        //{
        //    T[] copy = new T[array.Length];
        //    for (int i = 0; i < array.Length; i++)
        //    {
        //        copy[i] = array[i].DeepCopy();
        //    }
        //    return copy;
        //}

        //public static IList<T> CopyItems<T>(IList<T> list) where T : IDeepCopy<T>
        //{
        //    List<T> copy = new List<T>(list.Count);
        //    foreach (var item in list)
        //    {
        //        copy.Add(item.DeepCopy());
        //    }
        //    return copy;
        //}

        public static T[]? CopyItems<T>(T[]? array, Dictionary<object, object>? visited = null) where T : IDeepCopy<T>
        {
            if (array is null)
            {
                return null;
            }

            T[] copy = new T[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                copy[i] = array[i] is null ? default! : array[i].DeepCopy(visited);
            }
            return copy;
        }

        public static List<T>? CopyItems<T>(IList<T>? list, Dictionary<object, object>? visited = null) where T : IDeepCopy<T>
        {
            if (list is null)
            {
                return null;
            }

            List<T> copy = new List<T>(list.Count);
            foreach (var item in list)
            {
                copy.Add(item is null ? default! : item.DeepCopy(visited));
            }
            return copy;
        }

        public static void DiffReference<T>(
           T? left,
           T? right,
           List<DeepDiffEntry> diffs,
           string prefix,
           HashSet<object>? visited) where T : class, IDeepDiff<T>
        {
            if (ReferenceEquals(left, right)) return;

            if (left is null || right is null)
            {
                diffs.Add(new DeepDiffEntry(prefix, left, right));
                return;
            }

            left.DeepDiff(right, diffs, prefix, visited);
        }

        public static void DiffReferenceItems<T>(
            IReadOnlyList<T>? left,
            IReadOnlyList<T>? right,
            List<DeepDiffEntry> diffs,
            string prefix,
            HashSet<object>? visited) where T : class, IDeepDiff<T>
        {
            if (ReferenceEquals(left, right)) return;

            if (left is null || right is null)
            {
                diffs.Add(new DeepDiffEntry(prefix, left, right));
                return;
            }

            int minCount = Math.Min(left.Count, right.Count);
            for (int i = 0; i < minCount; i++)
            {
                DiffReference(left[i], right[i], diffs, $"{prefix}[{i}]", visited);
            }

            // Überzählige Elemente in left
            for (int i = minCount; i < left.Count; i++)
            {
                diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", left[i], null));
            }

            // Überzählige Elemente in right
            for (int i = minCount; i < right.Count; i++)
            {
                diffs.Add(new DeepDiffEntry($"{prefix}[{i}]", null, right[i]));
            }
        }

        public static T? MergeReference<T>(
    T? target,
    T? source,
    bool ignoreNulls,
    HashSet<object>? visited) where T : class, IDeepMerge<T>, new()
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
}
