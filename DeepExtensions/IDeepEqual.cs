using System.Collections.Generic;

namespace DeepExtensions
{
    public interface IDeepEqual<T>
    {
        bool IsDeepEqual(T other);
        bool IsDeepEqual(T? other, HashSet<ReferencePair>? visited);
    }
}
