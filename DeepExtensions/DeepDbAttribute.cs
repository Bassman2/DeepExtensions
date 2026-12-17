using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepDbAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepDbPropertyAttribute : Attribute
    {
        public DeepDbPropertyAttribute(string name) { }
        public LdapSource Source { get; set; } = LdapSource.Attribute;
        public string? Converter { get; set; } = null;
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepDbIgnoreAttribute : Attribute
    {
        public DeepDbIgnoreAttribute(string name) { }
    }
}
