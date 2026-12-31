using DeepExtensions;

namespace GeneratorTests.DeepEqual.Models;

[DeepEqual, DeepCopy]
public partial class EqualMainModel : EqualBaseModel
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

    public EqualLeafModel Leaf { get; set; } = new EqualLeafModel();

    public EqualLeafModel? NullableLeaf { get; set; } = null;

    public EqualLeafModel[] LeafArray { get; set; } = [];

    public EqualLeafModel[]? LeafNullableArray { get; set; }

    public EqualLeafModel?[] NullableLeafArray { get; set; } = [];

    public EqualLeafModel?[]? NullableLeafNullableArray { get; set; } = [];

    public List<EqualLeafModel> LeafList { get; set; } = [];

    public List<EqualLeafModel>? LeafNullableList { get; set; } = [];

    public List<EqualLeafModel?> NullableLeafList { get; set; } = [];

    public List<EqualLeafModel?>? NullableLeafNullableList { get; set; }

    // Ignore

    [DeepEqualIgnore, DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepEqualIgnore, DeepCopyIgnore]
    public double ValueX { get; set; }
}
