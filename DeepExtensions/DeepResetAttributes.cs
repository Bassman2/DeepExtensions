using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepResetAttribute : Attribute
    {
        public DeepResetAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepResetIgnoreAttribute : Attribute
    {
        public DeepResetIgnoreAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepResetPropertyAttribute : Attribute
    {
        public DeepResetPropertyAttribute(object? _)
        { }
    }
}
