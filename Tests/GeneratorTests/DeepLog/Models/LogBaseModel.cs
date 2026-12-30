using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepLog.Models;

public partial class LogBaseModel
{
    public string BaseName { get; set; } = "";
    public double BaseValue { get; set; }

    public LogLeafModel BaseLeaf { get; set; } = new LogLeafModel();

    public LogLeafModel? BaseLeafNull { get; set; } = null;

    public List<LogLeafModel> BaseLeaveList { get; set; } = [];

    public LogLeafModel[] BaseLeaveArray { get; set; } = [];

    [DeepCopyIgnore]
    public string BaseNameX { get; set; } = ""; 

    [DeepCopyIgnore]
    public double BaseValueX { get; set; }
}
