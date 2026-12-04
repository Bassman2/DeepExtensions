using System;

namespace DeepExtensions
{
    public class KeyEqualityComparer<T, TKey> : System.Collections.Generic.IEqualityComparer<T>
    {
        private readonly Func<T, TKey> _keySelector;

        public KeyEqualityComparer(Func<T, TKey> keySelector)
        {
            _keySelector = keySelector ?? throw new ArgumentNullException(nameof(keySelector));
        }

        public bool Equals(T x, T y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x == null || y == null) return false;
            return Equals(_keySelector(x), _keySelector(y));
        }

        public int GetHashCode(T obj)
        {
            if (obj == null) return 0;
            return _keySelector(obj)?.GetHashCode() ?? 0;
        }
    }
}
