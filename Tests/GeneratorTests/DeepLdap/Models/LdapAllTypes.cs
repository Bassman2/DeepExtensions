using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepLdap.Models;

[Flags]
public enum LdapAllTypesFlags
{
    None = 0,
    Flag1 = 1,
    Flag2 = 2,
    Flag3 = 4
}

[DeepLdap]
public partial class LdapAllTypes
{
    public bool BoolProperty { get; set; }

    public bool? NullableBoolProperty { get; set; }

    public short ShortProperty { get; set; }

    public short? NullableShortProperty { get; set; }

    public int IntProperty { get; set; }

    public int? NullableIntProperty { get; set; }

    public long LongProperty { get; set; }

    public long? NullableLongProperty { get; set; }

    public ushort UShortProperty { get; set; }

    public ushort? NullableUShortProperty { get; set; }

    public uint UIntProperty { get; set; }

    public uint? NullableUIntProperty { get; set; }

    public ulong ULongProperty { get; set; }

    public ulong? NullableULongProperty { get; set; }

    public string StringProperty { get; set; } = null!;

    public string? NullableStringProperty { get; set; }

    public List<string> StringListProperty { get; set; } = [];

    public List<string>? NullableStringListProperty { get; set; }

    public string[] StringArrayProperty { get; set; } = [];

    public string[]? NullableStringArrayProperty { get; set; }

    public Guid GuidProperty { get; set; }

    public Guid? NullableGuidProperty { get; set; }

    public DateTime DateTimeProperty { get; set; }

    public DateTime? NullableDateTimeProperty { get; set; }

    public DateTimeOffset DateTimeOffsetProperty { get; set; }

    public DateTimeOffset? NullableDateTimeOffsetProperty { get; set; }

    public byte[] ByteArrayProperty { get; set; } = [];

    public byte[]? NullableByteArrayProperty { get; set; }  

    public LdapAllTypesFlags EnumProperty { get; set; }

    public LdapAllTypesFlags? NullableEnumProperty { get; set; }

}
