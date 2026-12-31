using DeepExtensions;

namespace GeneratorNoNullableTests.DeepEqual.Models;

public partial class EqualBaseModel
{
    public string BaseName { get; set; } = "";
    public double BaseValue { get; set; }

    public EqualLeafModel BaseLeaf { get; set; } = new EqualLeafModel();

    public List<EqualLeafModel> BaseLeafList { get; set; } = [];

    public EqualLeafModel[] BaseLeafArray { get; set; } = [];

    [DeepEqualIgnore, DeepCopyIgnore]
    public string BaseNameX { get; set; } = "";

    [DeepEqualIgnore, DeepCopyIgnore]
    public double BaseValueX { get; set; }
}
