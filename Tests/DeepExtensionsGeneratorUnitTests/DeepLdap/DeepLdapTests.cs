using DeepExtensionsGeneratorUnitTests.DeepLdap.Models;

namespace DeepExtensionsGeneratorUnitTests.DeepLdap;

[TestClass]
public sealed class DeepLdapTests
{
    [TestMethod]
    public void DeepLdapTest()
    {
        //var expectedGuid = Guid.NewGuid();
        //var expectedBytes = new byte[] { 1, 2, 3, 4 };

        //var entry = LdapTestHelper.CreateEntry(
        //    "CN=Test,DC=example,DC=com",
        //    ("BoolProperty", ["TRUE"]),
        //    ("IntProperty", ["42"]),
        //    ("UIntProperty", ["2147483648"]), // 0x80000000
        //    ("StringProperty", ["Hallo Welt"]),
        //    ("StringListProperty", ["Wert1", "Wert2"]),
        //    ("GuidProperty", [expectedGuid.ToByteArray()]),
        //    ("DateTimeProperty", ["20261219120000.0Z"]),
        //    ("ByteArrayProperty", [expectedBytes]),
        //    ("EnumProperty", ["5"]) // Flag1 | Flag3
        //);

        //var model = entry.ToLdapAllTypes();

        //Assert.IsTrue(model.BoolProperty);
        //Assert.IsNull(model.NullableBoolProperty);
        //Assert.AreEqual(42, model.IntProperty);
        //Assert.AreEqual(2147483648u, model.UIntProperty);
        //Assert.AreEqual(expectedGuid, model.GuidProperty);
        //Assert.AreEqual(LdapAllTypesFlags.Flag1 | LdapAllTypesFlags.Flag3, model.EnumProperty);

        var expectedGuid = Guid.NewGuid();
        var expectedNullableGuid = Guid.NewGuid();
        var expectedBytes = new byte[] { 1, 2, 3, 4 };
        var expectedNullableBytes = new byte[] { 5, 6, 7, 8 };
        var expectedDateTime = new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);
        var expectedDateTimeOffset = new DateTimeOffset(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);

        var entry = LdapTestHelper.CreateEntry(
            "CN=Test,DC=example,DC=com",
            ("BoolProperty", ["TRUE"]),
            ("NullableBoolProperty", ["FALSE"]),
            ("ShortProperty", ["-123"]),
            ("NullableShortProperty", ["456"]),
            ("IntProperty", ["42"]),
            ("NullableIntProperty", ["-99"]),
            ("LongProperty", ["9223372036854775800"]),
            ("NullableLongProperty", ["-9223372036854775800"]),
            ("UShortProperty", ["65000"]),
            ("NullableUShortProperty", ["1234"]),
            ("UIntProperty", ["2147483648"]), // 0x80000000 als uint
            ("NullableUIntProperty", ["-2147483648"]), // 0x80000000 als negativer AD-int-String
            ("ULongProperty", ["18446744073709551615"]),
            ("NullableULongProperty", ["999999999999"]),
            ("StringProperty", ["Hallo Welt"]),
            ("NullableStringProperty", ["Optionaler Text"]),
            ("StringListProperty", ["Wert1", "Wert2"]),
            ("NullableStringListProperty", ["Opt1", "Opt2"]),
            ("StringArrayProperty", ["Arr1", "Arr2"]),
            ("NullableStringArrayProperty", ["OptArr1", "OptArr2"]),
            ("GuidProperty", [expectedGuid.ToByteArray()]),
            ("NullableGuidProperty", [expectedNullableGuid.ToString()]), // Testet zusätzlich das String-Guid-Fallback!
            ("DateTimeProperty", ["20261219120000.0Z"]),
            ("NullableDateTimeProperty", ["20261219120000.0Z"]),
            ("DateTimeOffsetProperty", ["20261219120000.0Z"]),
            ("NullableDateTimeOffsetProperty", ["20261219120000.0Z"]),
            ("ByteArrayProperty", [expectedBytes]),
            ("NullableByteArrayProperty", [expectedNullableBytes]),
            ("EnumProperty", ["5"]), // Flag1 | Flag3
            ("NullableEnumProperty", ["Flag2, Flag3"]) // Testet zusätzlich das String-Enum-Parsing!
        );

        var model = entry.ToLdapAllTypes();

        // Bool
        Assert.IsTrue(model.BoolProperty);
        Assert.IsFalse(model.NullableBoolProperty);

        // Signed Integers
        Assert.AreEqual((short)-123, model.ShortProperty);
        Assert.AreEqual((short)456, model.NullableShortProperty);
        Assert.AreEqual(42, model.IntProperty);
        Assert.AreEqual(-99, model.NullableIntProperty);
        Assert.AreEqual(9223372036854775800L, model.LongProperty);
        Assert.AreEqual(-9223372036854775800L, model.NullableLongProperty);

        // Unsigned Integers
        Assert.AreEqual((ushort)65000, model.UShortProperty);
        Assert.AreEqual((ushort)1234, model.NullableUShortProperty);
        Assert.AreEqual(2147483648u, model.UIntProperty);
        Assert.AreEqual(2147483648u, model.NullableUIntProperty);
        Assert.AreEqual(18446744073709551615ul, model.ULongProperty);
        Assert.AreEqual(999999999999ul, model.NullableULongProperty);

        // Strings & Collections
        Assert.AreEqual("Hallo Welt", model.StringProperty);
        Assert.AreEqual("Optionaler Text", model.NullableStringProperty);
        CollectionAssert.AreEqual(new List<string> { "Wert1", "Wert2" }, model.StringListProperty);
        CollectionAssert.AreEqual(new List<string> { "Opt1", "Opt2" }, model.NullableStringListProperty);
        CollectionAssert.AreEqual(new[] { "Arr1", "Arr2" }, model.StringArrayProperty);
        CollectionAssert.AreEqual(new[] { "OptArr1", "OptArr2" }, model.NullableStringArrayProperty);

        // Guids
        Assert.AreEqual(expectedGuid, model.GuidProperty);
        Assert.AreEqual(expectedNullableGuid, model.NullableGuidProperty);

        // Dates
        Assert.AreEqual(expectedDateTime, model.DateTimeProperty.ToUniversalTime());
        Assert.AreEqual(expectedDateTime, model.NullableDateTimeProperty?.ToUniversalTime());
        Assert.AreEqual(expectedDateTimeOffset, model.DateTimeOffsetProperty);
        Assert.AreEqual(expectedDateTimeOffset, model.NullableDateTimeOffsetProperty);

        // Byte Arrays
        CollectionAssert.AreEqual(expectedBytes, model.ByteArrayProperty);
        CollectionAssert.AreEqual(expectedNullableBytes, model.NullableByteArrayProperty);

        // Enums
        Assert.AreEqual(LdapAllTypesFlags.Flag1 | LdapAllTypesFlags.Flag3, model.EnumProperty);
        Assert.AreEqual(LdapAllTypesFlags.Flag2 | LdapAllTypesFlags.Flag3, model.NullableEnumProperty);

    }

    [TestMethod]
    public void DeepLdapTest_AllNullableTypesNullWhenMissing()
    {
        var entry = LdapTestHelper.CreateEntry("CN=Empty,DC=example,DC=com");

        var model = entry.ToLdapAllTypes();

        Assert.IsNull(model.NullableBoolProperty);
        Assert.IsNull(model.NullableShortProperty);
        Assert.IsNull(model.NullableIntProperty);
        Assert.IsNull(model.NullableLongProperty);
        Assert.IsNull(model.NullableUShortProperty);
        Assert.IsNull(model.NullableUIntProperty);
        Assert.IsNull(model.NullableULongProperty);
        Assert.IsNull(model.NullableStringProperty);
        Assert.IsNull(model.NullableStringListProperty);
        Assert.IsNull(model.NullableStringArrayProperty);
        Assert.IsNull(model.NullableGuidProperty);
        Assert.IsNull(model.NullableDateTimeProperty);
        Assert.IsNull(model.NullableDateTimeOffsetProperty);
        Assert.IsNull(model.NullableByteArrayProperty);
        Assert.IsNull(model.NullableEnumProperty);
    }
}

