namespace DeepExtensions.SourceGenerators;

[Flags]
public enum DeepFeatureTypes 
{
    // flags with global class file scope

    Copy  = 1 << 0,
    Db = 1 << 1,
    Diff = 1 << 2,
    Dto = 1 << 3,  // no global class
    Equal = 1 << 4,     
    Ldap  = 1 << 5,
    Log = 1 << 6,
    Map = 1 << 7,
    Patch = 1 << 8,
    Reset = 1 << 9,
    Validate = 1 << 10,

    // planned

    GlobalClass = Copy | Db | Diff | Equal | Ldap | Log | Map |  Patch | Reset | Validate,

    // flags with own class file scope

};


