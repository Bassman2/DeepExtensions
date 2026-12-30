using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepReset.Models;

public partial class ResetBaseModel
{
    public string BaseName { get; set; } = "";
    public double BaseValue { get; set; }

    public ResetLeafModel BaseLeaf { get; set; } = new ResetLeafModel();

    public ResetLeafModel? BaseLeafNull { get; set; } = null;

    public List<ResetLeafModel> BaseLeaveList { get; set; } = [];

    public ResetLeafModel[] BaseLeaveArray { get; set; } = [];

    [DeepResetIgnore]
    public string BaseNameX { get; set; } = ""; 

    [DeepResetIgnore]
    public double BaseValueX { get; set; }
}
