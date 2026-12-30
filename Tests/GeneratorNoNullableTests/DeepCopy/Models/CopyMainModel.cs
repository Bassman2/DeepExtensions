using DeepExtensions;

namespace GeneratorNoNullableTests.DeepCopy.Models;

[DeepCopy]
public partial class CopyMainModel : CopyBaseModel
{
    // Value

    public string Name { get; set; } = "";
 
    public double Value { get; set; }

    public double[] ValueArray { get; set; } = null;

    public List<double> ValueList { get; set; } = [];

    // Reference

    public CopyLeafModel Leaf { get; set; } = new CopyLeafModel();

    public CopyLeafModel[] LeafArray { get; set; } = [];
    
    public List<CopyLeafModel> LeafList { get; set; } = [];

    [DeepCopyIgnore]
    public string NameX { get; set; } = "";

    [DeepCopyIgnore]
    public double ValueX { get; set; }
}
