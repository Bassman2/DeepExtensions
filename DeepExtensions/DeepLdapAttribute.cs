using System;

namespace DeepExtensions
{
    public enum LdapSource { Attribute, DistinguishedName }



    [AttributeUsage(AttributeTargets.Class)]
    public class DeepLdapAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepLdapPropertyAttribute : Attribute
    {
        public DeepLdapPropertyAttribute() { }

        public DeepLdapPropertyAttribute(string _) { }

        public LdapSource Source { get; set; } = LdapSource.Attribute;
        public string? Converter { get; set; } = null;
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepLdapIgnoreAttribute : Attribute
    {
        public DeepLdapIgnoreAttribute() { }
    }

}
