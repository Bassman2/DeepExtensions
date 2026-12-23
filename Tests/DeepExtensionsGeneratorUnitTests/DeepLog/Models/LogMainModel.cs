using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepLog.Models;

[DeepLog]
public partial class LogMainModel : LogBaseModel
{
    public string Name { get; set; } = "";
    public double Value { get; set; }

    public LogLeafModel Leaf { get; set; } = new LogLeafModel();

    public LogLeafModel? LeafNull { get; set; } = null;

    public List<LogLeafModel> LeaveList { get; set; } = [];

    public LogLeafModel[] LeaveArray { get; set; } = [];

    [DeepLogIgnore]
    public string NameX { get; set; } = "";

    [DeepLogIgnore]
    public double ValueX { get; set; }

    [DeepLogMask]
    public string? Password { get; set; }
}
