using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDb.Models;

[DeepDb]
public partial class ConfigurationSection
{
    [DeepDbPrimaryKey]
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    /// <summary>
    /// null if global readonly section, otherwise a project section
    /// </summary>
    public string? ProjectId { get; set; } = null;
}
