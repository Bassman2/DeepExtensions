using System;
using System.Runtime.CompilerServices;

namespace DeepExtensions
{
    public readonly struct ReferencePair : IEquatable<ReferencePair>
    {
        private readonly object left;
        private readonly object right;

        public ReferencePair(object left, object right)
        {
            this.left = left;
            this.right = right;
        }

        public bool Equals(ReferencePair other) =>
            ReferenceEquals(left, other.left) && ReferenceEquals(right, other.right);

        public override bool Equals(object obj) =>
            obj is ReferencePair other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + RuntimeHelpers.GetHashCode(left);
                hash = hash * 31 + RuntimeHelpers.GetHashCode(right);
                return hash;
            }
        }
        
    }
}
