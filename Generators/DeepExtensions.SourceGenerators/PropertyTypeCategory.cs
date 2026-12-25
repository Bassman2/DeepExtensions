namespace DeepExtensions.SourceGenerators;

internal enum PropertyTypeCategory
{
    Unknown,

    Value,

    ValueArray,

    ValueList,

    Reference,

    ReferenceArray,
    
    ReferenceList,
    
    //NullableValue,
    
    //NullableReference,
    
    Special, // TODO find a better name

    // for map only
    ConverterFunc,
    ConverterClass
}
