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
}
