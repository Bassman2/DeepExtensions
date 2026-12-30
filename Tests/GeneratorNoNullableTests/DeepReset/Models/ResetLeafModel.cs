using DeepExtensions;

namespace DeepExtensionsGeneratorNullableDisabledUnitTests.DeepReset.Models;

public partial class ResetLeafModel
{
    public string Name { get; set; } = "";
    public double Value { get; set; }

    [DeepResetIgnore]
    public string NameX { get; set; } = "";

    [DeepResetIgnore]
    public double ValueX { get; set; }
}
