using System;
using System.Collections.Generic;

namespace DeepExtensions
{
    public sealed class DeepDiffEntry : IEquatable<DeepDiffEntry>
    {
        public string Path { get; }
        public object? OldValue { get; }
        public object? NewValue { get; }

        public DeepDiffEntry(string path, object? oldValue, object? newValue)
        {
            Path = path;
            OldValue = oldValue;
            NewValue = newValue;
        }

        public override string ToString() 
            => $"{Path}: {OldValue ?? "null"} -> {NewValue ?? "null"}";

        public bool Equals(DeepDiffEntry? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return Path == other.Path && Equals(OldValue, other.OldValue) && Equals(NewValue, other.NewValue);
        }

        public override bool Equals(object? obj) 
            => Equals(obj as DeepDiffEntry);

        public override int GetHashCode()
            => (Path, OldValue, NewValue).GetHashCode();
    }
}
