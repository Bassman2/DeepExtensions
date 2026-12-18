using DeepExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeepExtensionsGeneratorUnitTests.DeepLdapDb.Models;


[DeepDb, DeepLdap]
public partial class LdapUser
{
    [DeepLdapProperty("objectGUID")]
    [DeepDbProperty("Id")]
    public Guid? ObjectGUID { get; set; }

    [DeepLdapProperty(Source = LdapSource.DistinguishedName)]
    [DeepDbProperty("Dn")]
    public string DistinguishedName { get; set; } = null!;

    [DeepLdapProperty("cn")]
    [DeepDbProperty("CommonName")]
    public string Name { get; set; } = null!;


    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public string? Key { get; set; }

    public string? GivenName { get; set; }

    [DeepLdapProperty("sn")]
    [DeepDbProperty("LastName")]
    public string? Surname { get; set; }

    public string? UserPrincipalName { get; set; }

    public string? Company { get; set; }

    public string? Title { get; set; }

    public string? SAMAccountName { get; set; }

    public string? Manager { get; set; }

    public string? Mail { get; set; }

    [DeepLdapProperty("userAccountControl", Converter = nameof(ConvertEnabled))]
    [DeepDbProperty("IsEnabled")]
    public bool Enabled { get; set; }

    public DateTime? AccountExpires { get; set; }

    [DeepLdapProperty("thumbnailPhoto")]
    public byte[]? Photo { get; set; }

    private static bool ConvertEnabled(int uac) => (uac & 0x0002) == 0; // 0x0002 = ACCOUNTDISABLE
}
