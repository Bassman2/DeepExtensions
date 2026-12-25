using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDiff.Models;

public partial class DiffBaseModel
{
    public string BaseName { get; set; } = "";
    public double BaseValue { get; set; }

    public DiffLeafModel BaseLeaf { get; set; } = new DiffLeafModel();

    public DiffLeafModel? BaseLeafNull { get; set; } = null;

    public List<DiffLeafModel> BaseLeaveList { get; set; } = [];

    public DiffLeafModel[] BaseLeaveArray { get; set; } = [];

    [DeepCopyIgnore]
    public string BaseNameX { get; set; } = ""; 

    [DeepCopyIgnore]
    public double BaseValueX { get; set; }
}
