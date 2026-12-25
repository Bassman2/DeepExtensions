using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions
{
    public interface IDeepMerge<in T>
    {
        void DeepMerge(T? source, bool ignoreNulls = false);
        void DeepMerge(T? source, bool ignoreNulls, HashSet<object>? visited);
    }
}
