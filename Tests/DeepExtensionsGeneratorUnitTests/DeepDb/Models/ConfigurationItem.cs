using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDb.Models;

[DeepDb("TableConfigurationItem")]
public partial class ConfigurationItem
{
    [DeepDbPrimaryKey]
    public int Id { get; set; }

    public int SectionId { get; set; }

    public string ProjectId { get; set; } = null!;

    public string? Section { get; set; }

    public string? ProcessGroup { get; set; }

    [DeepDbProperty("Name_xyz")]
    public string? Name { get; set; }

    public string? Owner { get; set; }

    public string? TargetStatus { get; set; }

    public string? UpdateFrequency { get; set; }

    public string? ReviewMethod { get; set; }

    public string? PrimaryReviewers { get; set; }

    public string? AdditionalReviewers { get; set; }


}
