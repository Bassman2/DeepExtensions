using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDiff.Models;

public partial class DiffLeafModel
{
    public string Name { get; set; } = "";
    public double Value { get; set; }

    [DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepCopyIgnore]
    public double ValueX { get; set; }
}
