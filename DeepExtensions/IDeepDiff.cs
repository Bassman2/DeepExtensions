using System.Collections.Generic;

namespace DeepExtensions
{
    public interface IDeepDiff<T>
    {
        IReadOnlyList<DeepDiffEntry> DeepDiff(T? other);

        bool TryDeepDiff(T? other, out IReadOnlyList<DeepDiffEntry> diffs);

        void DeepDiff(T? other, List<DeepDiffEntry> diffs, string prefix = "", HashSet<ReferencePair>? visited = null);
    }
}
