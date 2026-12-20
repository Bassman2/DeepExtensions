## DeepEqual

Generates code for deep equal.

An opt-out / automatic matching approach is used. This means that all properties not marked with [DeepEqualIgnore] will be compared.

### Attributes

#### [DeepEqual]

The [DeepEqual] attribute only needs to be placed on the root element; it signals that a deep equal should be generated recursively for this class, all its base classes, and all its property classes.

#### [DeepEqualIgnore]

All properties with [DeepEqualIgnore] will be ignored.

### Examples

```
using DeepExtensions;

namespace Demo.Models;

[DeepEqual]
public partial class DemoModel
{
    public string Name { get; set; } = "Peter";

    public SubModel Sub { get; set; } = new SubModel();

    [DeepEqualIgnore]
    public int Num { get; set; } = 45;
}

// Generated

partial class DemoModel : IDeepEqual<DemoModel>
{
    public bool DeepEqual(DemoModel? value)
    {
        if (value is null) return false;
        return
            Name == value.Name &&
            ((Sub is null && value.Sub is null) || (Sub is not null && Sub.DeepEqual(value.Sub)));
    }
}
```



