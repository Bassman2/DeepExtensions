using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DeepCopyIgnoreAttribute : Attribute
    {
        public DeepCopyIgnoreAttribute()
        { }
    }
}
