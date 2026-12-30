using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepLog.Models;

public partial class LogLeafModel
{
    public string Name { get; set; } = "";
    public double Value { get; set; }

    [DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepCopyIgnore]
    public double ValueX { get; set; }
}
