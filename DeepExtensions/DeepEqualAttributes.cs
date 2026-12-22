using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepEqualAttribute : Attribute
    { 
        public DeepEqualAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepEqualIgnoreAttribute : Attribute
    {
        public DeepEqualIgnoreAttribute()
        { }
    }
}
