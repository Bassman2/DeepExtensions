using DeepExtensionsGeneratorUnitTests.DeepLdap.Models;

namespace DeepExtensionsGeneratorUnitTests.DeepLdap;

[TestClass]
public sealed class DeepLdapTests
{
    [TestMethod]
    public void DeepLdapTest()
    {
        var expectedGuid = Guid.NewGuid();
        var expectedBytes = new byte[] { 1, 2, 3, 4 };

        var entry = LdapTestHelper.CreateEntry(
            "CN=Test,DC=example,DC=com",
            ("BoolProperty", ["TRUE"]),
            ("IntProperty", ["42"]),
            ("UIntProperty", ["2147483648"]), // 0x80000000
            ("StringProperty", ["Hallo Welt"]),
            ("StringListProperty", ["Wert1", "Wert2"]),
            ("GuidProperty", [expectedGuid.ToByteArray()]),
            ("DateTimeProperty", ["20261219120000.0Z"]),
            ("ByteArrayProperty", [expectedBytes]),
            ("EnumProperty", ["5"]) // Flag1 | Flag3
        );

        var model = entry.ToLdapAllTypes();

        Assert.IsTrue(model.BoolProperty);
        Assert.IsNull(model.NullableBoolProperty);
        Assert.AreEqual(42, model.IntProperty);
        Assert.AreEqual(2147483648u, model.UIntProperty);
        Assert.AreEqual(expectedGuid, model.GuidProperty);
        Assert.AreEqual(LdapAllTypesFlags.Flag1 | LdapAllTypesFlags.Flag3, model.EnumProperty);
    }
}

