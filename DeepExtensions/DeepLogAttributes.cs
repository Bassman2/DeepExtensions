using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepLogAttribute : Attribute
    {
        public DeepLogAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepLogIgnoreAttribute : Attribute
    {
        public DeepLogIgnoreAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepLogMaskAttribute : Attribute
    {
        public DeepLogMaskAttribute()
        { }
    }
}
