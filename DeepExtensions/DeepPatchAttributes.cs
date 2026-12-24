using System;

namespace DeepExtensions
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DeepPatchAttribute : Attribute
    {
        public DeepPatchAttribute()
        { }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeepPatchIgnoreAttribute : Attribute
    {
        public DeepPatchIgnoreAttribute()
        { }
    }
}
