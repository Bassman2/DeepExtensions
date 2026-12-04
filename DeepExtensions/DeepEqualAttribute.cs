using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepEqualAttribute : Attribute
    { 
        public DeepEqualAttribute()
        { }
    }
}
