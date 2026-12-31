using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions;

public static class DeepCopyHelper
{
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

}
