using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDiff.Models;

public partial class DiffLeafModel
{
    public string Name { get; set; } = "";
    public double Value { get; set; }

    [DeepDiffIgnore]
    public string NameX { get; set; } = "";

    [DeepDiffIgnore]
    public double ValueX { get; set; }
}
