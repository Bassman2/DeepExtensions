using DeepExtensions;

namespace GeneratorTests.DeepDiff.Models;

public partial class DiffLeafModel
{
    public string Name { get; set; } = "";
    public double Value { get; set; }

    [DeepDiffIgnore, DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepDiffIgnore, DeepCopyIgnore]
    public double ValueX { get; set; }
}
