using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DeepMapPropertyAttribute : Attribute
    {
        public DeepMapPropertyAttribute()
        { }

        public DeepMapPropertyAttribute(string modelPropertyName)
        {
            ModelPropertyName = modelPropertyName;
        }

        public string? ModelPropertyName { get; } = null;
        public string? Converter { get; set; } = null;
        public Type? ConverterType { get; set; } = null;

    }
}
