using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepDiffAttribute : Attribute
    {
        public DeepDiffAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepDiffIgnoreAttribute : Attribute
    {
        public DeepDiffIgnoreAttribute()
        { }
    }
}
