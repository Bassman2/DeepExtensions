using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDiff.Models;

[DeepDiff]
public partial class DiffMainModel : DiffBaseModel
{
    public string Name { get; set; } = "";
    public string? NullableName { get; set; } 

    public double Value { get; set; }
    public double? NullableValue { get; set; }

    public DiffLeafModel Leaf { get; set; } = new DiffLeafModel();

    public DiffLeafModel? NullableLeaf { get; set; } = null;

    public DiffLeafModel[] LeaveArray { get; set; } = [];

    public DiffLeafModel[]? LeaveNullableArray { get; set; } 

    public DiffLeafModel?[] NullableLeaveArray { get; set; } = [];

    public DiffLeafModel?[]? NullableLeaveNullableArray { get; set; } = [];

    public List<DiffLeafModel> LeaveList { get; set; } = [];

    public List<DiffLeafModel>? LeaveNullableList { get; set; } = [];

    public List<DiffLeafModel?> NullableLeaveList { get; set; } = [];

    public List<DiffLeafModel?>? NullableLeaveNullableList { get; set; } 


    [DeepDiffIgnore]
    public string NameX { get; set; } = "";

    [DeepDiffIgnore]
    public double ValueX { get; set; }
}
