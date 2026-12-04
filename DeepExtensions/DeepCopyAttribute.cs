using System;

namespace DeepExtensions
{

    [AttributeUsage(AttributeTargets.Class)]
    public class DeepCopyAttribute : Attribute
    { 
        public DeepCopyAttribute()
        { }
    }
}