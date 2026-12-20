namespace DeepExtensions.SourceGenerators;

[Flags]
public enum GenFlags { Copy = 1, Equal = 2, Dto = 4, Ldap = 8, Db = 16, Map = 32 };

public class GenData { public GenFlags Flags = 0; }
