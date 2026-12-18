using DeepExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensionsGeneratorUnitTests.DeepLdapDb.Models;

[DeepDb, DeepLdap]
public partial class LdapGroup
{
    [DeepLdapProperty(Source = LdapSource.DistinguishedName)]
    [DeepDbProperty("Dn")]
    public string DistinguishedName { get; set; } = null!;

    [DeepLdapProperty("objectGUID")]
    [DeepDbProperty("Id")]
    public Guid ObjectGUID { get; set; }

    [DeepLdapProperty("cn")]
    [DeepDbProperty("CommonName")]
    public string Name { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? Description { get; set; }

    public string? SAMAccountName { get; set; }

    public string? Mail { get; set; }

    [DeepLdapProperty("groupType", Converter = nameof(ConvertIsSecurityGroup))]
    [DeepDbProperty("IsSecurityGroup")]
    public bool IsSecurityGroup { get; set; }

    [DeepLdapIgnore]
    public string? Key { get; set; }

    [DeepLdapIgnore]
    public bool IsProjectGroup { get; set; }

    private static bool ConvertIsSecurityGroup(int groupType)
        => (groupType & unchecked((int)0x80000000)) != 0;
}
