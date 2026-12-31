using DeepExtensions;

namespace GeneratorTests.DeepDiff.Models;

public partial class DiffBaseModel
{
    public string BaseName { get; set; } = "";
    public double BaseValue { get; set; }

    public DiffLeafModel BaseLeaf { get; set; } = new DiffLeafModel();

    public DiffLeafModel? BaseLeafNull { get; set; } = null;

    public List<DiffLeafModel> BaseLeafList { get; set; } = [];

    public DiffLeafModel[] BaseLeafArray { get; set; } = [];

    [DeepDiffIgnore, DeepCopyIgnore]
    public string BaseNameX { get; set; } = ""; 

    [DeepDiffIgnore, DeepCopyIgnore]
    public double BaseValueX { get; set; }
}
