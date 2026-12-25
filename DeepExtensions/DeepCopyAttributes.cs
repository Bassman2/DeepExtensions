using System;

namespace DeepExtensions
{

    [AttributeUsage(AttributeTargets.Class)]
    public class DeepCopyAttribute : Attribute
    { 
        public DeepCopyAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepCopyIgnoreAttribute : Attribute
    {
        public DeepCopyIgnoreAttribute()
        { }
    }
}