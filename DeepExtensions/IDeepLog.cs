using System.Collections.Generic;
using System.Text;

namespace DeepExtensions
{
    public interface IDeepLog
    {
        string ToDeepLog();

        void AppendDeepLog(StringBuilder sb, int indent, HashSet<object> visited);
    }
}
