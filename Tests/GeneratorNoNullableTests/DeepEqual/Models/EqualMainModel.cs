using DeepExtensions;

namespace GeneratorNoNullableTests.DeepEqual.Models;

[DeepEqual, DeepCopy]
public partial class EqualMainModel : EqualBaseModel
{
    // Value

    public string Name { get; set; } = "";
 
    public double Value { get; set; }

    public double[] ValueArray { get; set; } = null;

    public List<double> ValueList { get; set; } = [];

    // Reference

    public EqualLeafModel Leaf { get; set; } = new EqualLeafModel();

    public EqualLeafModel[] LeafArray { get; set; } = [];
    
    public List<EqualLeafModel> LeafList { get; set; } = [];

    [DeepEqualIgnore, DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepEqualIgnore, DeepCopyIgnore]
    public double ValueX { get; set; }
}
