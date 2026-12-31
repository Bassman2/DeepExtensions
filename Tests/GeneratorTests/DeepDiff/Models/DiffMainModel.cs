using DeepExtensions;

namespace GeneratorTests.DeepDiff.Models;

[DeepDiff, DeepCopy]
public partial class DiffMainModel : DiffBaseModel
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

    public DiffLeafModel Leaf { get; set; } = new DiffLeafModel();

    public DiffLeafModel? NullableLeaf { get; set; } = null;

    public DiffLeafModel[] LeafArray { get; set; } = [];

    public DiffLeafModel[]? LeafNullableArray { get; set; } 

    public DiffLeafModel?[] NullableLeafArray { get; set; } = [];

    public DiffLeafModel?[]? NullableLeafNullableArray { get; set; } = [];

    public List<DiffLeafModel> LeafList { get; set; } = [];

    public List<DiffLeafModel>? LeafNullableList { get; set; } = [];

    public List<DiffLeafModel?> NullableLeafList { get; set; } = [];

    public List<DiffLeafModel?>? NullableLeafNullableList { get; set; } 


    [DeepDiffIgnore, DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepDiffIgnore, DeepCopyIgnore]
    public double ValueX { get; set; }
}
