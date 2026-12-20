namespace DeepExtensions.SourceGenerators;

[Flags]
public enum DeepFeatureTypes 
{
    // flags with global class file scope

    Copy  = 1 << 0, 
    Equal = 1 << 1,     
    Ldap  = 1 << 2, 
    Db    = 1 << 3,     
    Map   = 1 << 4,

    // planned
    Diff = 1 << 5,
    Patch = 1 << 6,
    Validate = 1 << 7,
    Reset = 1 << 8,
    Log = 1 << 9,

    GlobalClass = Copy | Equal | Ldap | Db | Map | Diff | Patch | Validate | Reset | Log,

    // flags with own class file scope

    Dto   = 1 << 10,
};


