namespace DeepExtensions.SourceGenerators;

internal enum PropertyTypeCategory
{
    Unknown,
    ReferenceArray,
    ValueArray,
    ReferenceList,
    ValueList,
    Reference,
    NullableReference,
    Value,

    Special, // TODO find a better name

    // for map only
    ConverterFunc,
    ConverterClass
}
