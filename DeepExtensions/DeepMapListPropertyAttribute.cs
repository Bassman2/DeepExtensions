using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DeepMapListPropertyAttribute : Attribute
    {
        public DeepMapListPropertyAttribute()
        { }

        public DeepMapListPropertyAttribute(string modelPropertyName)
        {
            ModelPropertyName = modelPropertyName;
        }

        public string? ModelPropertyName { get; } = null;
    }
}
