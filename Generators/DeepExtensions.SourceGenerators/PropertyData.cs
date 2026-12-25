namespace DeepExtensions.SourceGenerators;

internal record struct PropertyData(
    IPropertySymbol Prop, 
    string PropName, 
    PropertyTypeCategory PropType,
    bool IsPropertyNullable,
    bool IsItemNullable);
