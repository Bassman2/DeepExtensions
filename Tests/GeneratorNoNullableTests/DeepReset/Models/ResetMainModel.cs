using DeepExtensions;

namespace DeepExtensionsGeneratorNullableDisabledUnitTests.DeepReset.Models;

[DeepReset]
public partial class ResetMainModel : ResetBaseModel
{
    // Value

    public string Name { get; set; } = "";
 
    public double Value { get; set; }

    public double[] ValueArray { get; set; } = null;

    public List<double> ValueList { get; set; } = [];

    // Reference

    public ResetLeafModel Leaf { get; set; } = new ResetLeafModel();

    public ResetLeafModel[] LeaveArray { get; set; } = [];
    
    public List<ResetLeafModel> LeaveList { get; set; } = [];

    [DeepResetIgnore]
    public string NameX { get; set; } = "";

    [DeepResetIgnore]
    public double ValueX { get; set; }

    [DeepResetProperty("Default")]
    public string DefaultName { get; set; } = "";

    [DeepResetProperty(9.9)]
    public double DefaultValue { get; set; }

    [DeepResetProperty(new[] { 4.6, 1.3, 4.7 })]
    public double[] DefaultValueArray { get; set; }
}
