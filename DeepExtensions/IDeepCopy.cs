using System.Collections.Generic;

namespace DeepExtensions
{
    public interface IDeepCopy<T>
    {
        T DeepCopy();
        T DeepCopy(Dictionary<object, object>? visited);
    }
}
