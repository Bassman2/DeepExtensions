namespace DeepExtensions.SourceGenerators;

[Flags]
public enum DeepFeatureTypes 
{
    // default classes

    Copy =          /**/ 1 << 0,
    Diff =          /**/ 1 << 1,
    Dto =           /**/ 1 << 2,  // no global class
    Equal =         /**/ 1 << 3,     
    Log =           /**/ 1 << 4,
    Merge =         /**/ 1 << 5,
    Patch =         /**/ 1 << 6,
    Reset =         /**/ 1 << 7,

    // MVVM

    Map =           /**/ 1 << 8,
    Validate =      /**/ 1 << 9,

    // special

    Db =            /**/ 1 << 10,
    Ldap =          /**/ 1 << 11,

    // planned

    GlobalClass = Copy | Db | Diff | Equal | Ldap | Log | Map |  Patch | Reset | Validate,

    // flags with own class file scope

};


