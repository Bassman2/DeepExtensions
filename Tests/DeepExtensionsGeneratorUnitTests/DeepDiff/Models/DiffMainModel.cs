using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDiff.Models;

[DeepDiff]
public partial class DiffMainModel : DiffBaseModel
{
    public string Name { get; set; } = "";
    public double Value { get; set; }

    public DiffLeafModel Leaf { get; set; } = new DiffLeafModel();

    public DiffLeafModel? LeafNull { get; set; } = null;

    public List<DiffLeafModel> LeaveList { get; set; } = [];

    public DiffLeafModel[] LeaveArray { get; set; } = [];

    [DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepCopyIgnore]
    public double ValueX { get; set; }
}
