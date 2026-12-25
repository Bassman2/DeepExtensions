using System;
using System.Collections.Generic;

namespace DeepExtensions
{
    public static class DeepComparer
    {
        public static bool CompareItems<T>(T[] list1, T[] list2) where T : IDeepEqual<T>
        {
            if (list1 is null || list2 is null) return false;
            if (list1.Length != list2.Length) return false;
            for (int i = 0; i < list1.Length; i++)
            {
                var a = list1[i];
                var b = list2[i];
                if (a == null && b == null) continue;
                if (a == null || b == null) return false;

                if (!a.IsDeepEqual(b)) return false;
            }
            return true;
        }

        public static bool CompareItems<T>(IList<T> list1, IList<T> list2) where T : IDeepEqual<T>
        {
            if (list1 is null || list2 is null) return false;
            if (list1.Count != list2.Count) return false;
            for (int i = 0; i < list1.Count; i++)
            {
                var a = list1[i];
                var b = list2[i];
                if (a == null && b == null) continue;
                if (a == null || b == null) return false;

                if (!a.IsDeepEqual(b)) return false;
            }
            return true;
        }

        public static T[] CopyItems<T>(T[] array) where T : IDeepCopy<T>
        {
            T[] copy = new T[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                copy[i] = array[i].DeepCopy();
            }
            return copy;
        }

        public static IList<T> CopyItems<T>(IList<T> list) where T : IDeepCopy<T>
        {
            List<T> copy = new List<T>(list.Count);
            foreach (var item in list)
            {
                copy.Add(item.DeepCopy());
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
    }
}
