using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensions;

public enum DeepDtoMode
{
    /// <summary>
    /// All properties are included unless marked with [DeepDtoIgnore] (default).
    /// </summary>
    OptOut = 0,

    /// <summary>
    /// Only properties explicitly marked with [DeepDtoProperty] are included.
    /// </summary>
    OptIn = 1
}

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class DeepDtoAttribute : Attribute
{
    public DeepDtoAttribute() { }
    public DeepDtoAttribute(string _) { }  // Name parameter is optional, but allows for a more concise attribute usage.
    public DeepDtoAttribute(string _, DeepDtoMode _2) { }  // Name parameter is optional, but allows for a more concise attribute usage.

    public DeepDtoMode Mode { get; set; }

    /// <summary>
    /// Optional target namespace for the generated DTO. Defaults to the source class namespace.
    /// </summary>
    public string? Namespace { get; set; }
    
    /// <summary>
    /// When true, generates a 'partial record' instead of a 'partial class'.
    /// </summary>
    public bool AsRecord { get; set; }
}

/// <summary>
/// Excludes a property from one or all generated DTOs.
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = true)]
public sealed class DeepDtoIgnoreAttribute : Attribute
{
    public DeepDtoIgnoreAttribute() { }
    
    public DeepDtoIgnoreAttribute(string _) { }  // DtoName parameter is optional, but allows for a more concise attribute usage.
}

/// <summary>
/// Configures property mapping for a specific or all generated DTOs.
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = true)]
public sealed class DeepDtoPropertyAttribute : Attribute
{
    public DeepDtoPropertyAttribute() { }

    public DeepDtoPropertyAttribute(string _) { } // DtoName parameter is optional, but allows for a more concise attribute usage.  

    public DeepDtoPropertyAttribute(string _, string _2) { } // DtoName and PropertyName parameters are optional, but allow for a more concise attribute usage.

    public string? PropertyName { get; set; }

    /// <summary>
    /// Optional name of a converter method in the source class (consistent with DeepMap and DeepLdap).
    /// </summary>
    public string? Converter { get; set; }
}