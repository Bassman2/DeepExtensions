using DeepExtensions;
using GeneratorTests.DeepReset.Models;

namespace GeneratorTests.DeepCopy.Models;

[DeepCopy]
public partial class CopyMainModel : CopyBaseModel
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

    public CopyLeafModel Leaf { get; set; } = new CopyLeafModel();

    public CopyLeafModel? NullableLeaf { get; set; } = null;

    public CopyLeafModel[] LeafArray { get; set; } = [];

    public CopyLeafModel[]? LeafNullableArray { get; set; }

    public CopyLeafModel?[] NullableLeafArray { get; set; } = [];

    public CopyLeafModel?[]? NullableLeafNullableArray { get; set; } = [];

    public List<CopyLeafModel> LeafList { get; set; } = [];

    public List<CopyLeafModel>? LeafNullableList { get; set; } = [];

    public List<CopyLeafModel?> NullableLeafList { get; set; } = [];

    public List<CopyLeafModel?>? NullableLeafNullableList { get; set; }

    // Ignore

    [DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepCopyIgnore]
    public double ValueX { get; set; }
}
