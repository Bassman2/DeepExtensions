using DeepExtensions;

namespace DeepExtensionsGeneratorNullableDisabledUnitTests.DeepReset.Models;

public partial class ResetBaseModel
{
    public string BaseName { get; set; } = "";
    public double BaseValue { get; set; }

    public ResetLeafModel BaseLeaf { get; set; } = new ResetLeafModel();

    public List<ResetLeafModel> BaseLeaveList { get; set; } = [];

    public ResetLeafModel[] BaseLeaveArray { get; set; } = [];

    [DeepResetIgnore]
    public string BaseNameX { get; set; } = ""; 

    [DeepResetIgnore]
    public double BaseValueX { get; set; }
}
