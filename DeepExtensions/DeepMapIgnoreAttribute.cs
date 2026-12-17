using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DeepMapIgnoreAttribute : Attribute
    { 
        public DeepMapIgnoreAttribute()
        { }
    }
}
