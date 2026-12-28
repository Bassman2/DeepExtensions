using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepReset.Models;

[DeepReset]
public partial class ResetMainModel : ResetBaseModel
{
    public string Name { get; set; } = "";
    public string? NullableName { get; set; } 

    public double Value { get; set; }
    public double? NullableValue { get; set; }

    public ResetLeafModel Leaf { get; set; } = new ResetLeafModel();

    public ResetLeafModel? NullableLeaf { get; set; } = null;

    public ResetLeafModel[] LeaveArray { get; set; } = [];

    public ResetLeafModel[]? LeaveNullableArray { get; set; } 

    public ResetLeafModel?[] NullableLeaveArray { get; set; } = [];

    public ResetLeafModel?[]? NullableLeaveNullableArray { get; set; } = [];

    public List<ResetLeafModel> LeaveList { get; set; } = [];

    public List<ResetLeafModel>? LeaveNullableList { get; set; } = [];

    public List<ResetLeafModel?> NullableLeaveList { get; set; } = [];

    public List<ResetLeafModel?>? NullableLeaveNullableList { get; set; } 


    [DeepResetIgnore]
    public string NameX { get; set; } = "";

    [DeepResetIgnore]
    public double ValueX { get; set; }

    [DeepResetProperty("Default")]
    public string DefaultName { get; set; } = "";

    [DeepResetProperty(9.9)]
    public double DefaultValue { get; set; }
}
