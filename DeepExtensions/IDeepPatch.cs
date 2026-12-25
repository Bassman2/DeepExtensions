using System.Collections.Generic;

namespace DeepExtensions
{
    public interface IDeepPatch<in T>
    {
        bool DeepPatch(T? source);
        void DeepPatch(T? source, HashSet<object>? visited);
    }
}
