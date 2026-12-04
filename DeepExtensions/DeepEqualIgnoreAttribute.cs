using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DeepEqualIgnoreAttribute : Attribute
    { 
        public DeepEqualIgnoreAttribute()
        { }
    }
}
