using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class DeepMergeAttribute : Attribute
    {
        public bool IgnoreNulls { get; set; } = false;
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class DeepMergeIgnoreAttribute : Attribute { }
}
