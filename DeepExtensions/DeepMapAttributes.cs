using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepMapAttribute : Attribute
    {
        public DeepMapAttribute(Type modelType)
        {
            ModelType = modelType;
        }
        public Type ModelType { get; } 
    }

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

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepMapIgnoreAttribute : Attribute
    {
        public DeepMapIgnoreAttribute()
        { }
    }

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
