using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepReset.Models;

[DeepReset]
public partial class ResetMainModel : ResetBaseModel
{
    // Value

    public string Name { get; set; } = "";
    public string? NullableName { get; set; } 

    public double Value { get; set; }
    public double? NullableValue { get; set; }

    public double[] ValueArray { get; set; } = [];

    public double[]? ValueNullableArray { get; set; }

    public double?[] NullableValueArray { get; set; } = [];

    public double?[]? NullableValueNullableArray { get; set; } = [];

    public List<double> ValueList { get; set; } = [];

    public List<double>? ValueNullableList { get; set; } = [];

    public List<double?> NullableValueList { get; set; } = [];

    public List<double?>? NullableValueNullableList { get; set; }

    // Reference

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

    [DeepResetProperty(new[] { 4.6, 1.3, 4.7 })]
    public double[]? DefaultValueArray { get; set; }
}
