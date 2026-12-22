using DeepExtensions;

namespace Demo.DeepCopy;

[DeepCopyAttribute]
public partial class DemoModel : BaseModel
{
    public string Name { get; set; } = "Peter";

    public SubModel? Sub { get; set; } = new SubModel();

    [DeepCopyIgnore]
    public int Num { get; set; } = 45;
}

public partial class BaseModel
{
    public int Id { get; set; } = 1;
}

public partial class SubModel
{
    public string? Title { get; set; }
}