## DeepMap 

Mapping between Model and ViewModel trees

* Custom converters

### Attributes

In contrast to DeepCopy and DeepEqual, this approach uses explicit opt-in. This means that all properties intended for mapping must be decorated with [DeepMapProperty].

### Examples

#### Simple Types

Synchronizing properties with simple data types between the Model and the ViewModel. 

##### Model

```
using DeepExtensions;

namespace Demo.Models;

public class DemoModel
{
    public string Name { get; set; } = "Peter";
}
```
##### ViewModel

for C# 13 / .NET 9 and CommunityToolkit.Mvvm 8.4+ only

```
using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;

namespace Demo.ViewModels;

[DeepMap(typeof(DemoModel))]
public partial class DemoViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty]
    public partial string Name { get; set; }
}
```

#### List of Simple Types

Synchronizing properties with a list of simple data types between the Model and the ViewModel.

##### Model

```
namespace Demo.Models;

public class DemoModel
{
    public List<string> Names { get; set; } = [ "Peter", "Paul", "Mary"];
}
```

##### ViewModel

```
using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;

namespace Demo.ViewModels;

[DeepMap(typeof(DemoModel))]
public partial class DemoViewModel : ObservableObject
{
    // no partial, no set, no nullable, and no [ObservableProperty]
    [DeepMapProperty]
    public ObservableCollection<string> Names { get; }
}
```

#### Different Names

Synchronizing properties with different names between Model and ViewModel.

##### Model

```
namespace Demo.Models;

public class DemoModel
{
    public string Name { get; set; } = "Peter";
}
```

##### ViewModel

```
using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;

namespace Demo.ViewModels;

[DeepMap(typeof(DemoModel))]
public partial class DemoViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty(nameof(DemoModel.Name))]
    public partial string FirstName { get; set; }
}
```

#### Children

Synchronizing properties with children between Model and ViewModel.

##### Model

```
namespace Demo.Models;

public class RootModel
{
    public LeafModel? Leaf { get; set; } = new LeafModel();
}

public class LeafModel
{
    public string Name { get; set; } = "Peter";
}
```

##### ViewModel

```
using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;

namespace Demo.ViewModels;

[DeepMap(typeof(RootModel))]
public partial class RootViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty]
    public partial LeafViewModel? Leaf { get; set; }
}

[DeepMap(typeof(LeafModel))]
public partial class LeafViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty]
    public partial string Name { get; set; }
}

```

#### List of Children

Synchronizing properties with a list of children between Model and ViewModel.

##### Model

```
namespace Demo.Models;

public class RootModel
{
    public List<LeafModel> Leaves { get; set; } = [new LeafModel(), new LeafModel()];
}

public class LeafModel
{
    public string Name { get; set; } = "Peter";
}
```

##### ViewModel

```
using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;

namespace Demo.ViewModels;

[DeepMap(typeof(RootModel))]
public partial class RootViewModel : ObservableObject
{
    // no partial, no set, no nullable, and no [ObservableProperty]
    [DeepMapProperty]
    public ObservableCollection<LeafViewModel> Leaves { get; }
}

[DeepMap(typeof(LeafModel))]
public partial class LeafViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty]
    public partial string Name { get; set; }
}
```

#### Converter Functions

Synchronizing properties with converters between the Model and the ViewModel.
The converters can also be applied to lists and "list to simpleType" mappings.

##### Model

```
namespace Demo.Models;

public class DemoModel
{
    public int Num { get; set; } = 25;
}
```

##### ViewModel

```
using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;

namespace Demo.ViewModels;

[DeepMap(typeof(DemoModel))]
public partial class DemoViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty(Converter = "NumConvert")]
    public partial string Num { get; set; }

    private string GetNumConvert(int val) => val.ToString();
    private int SetNumConvert(string val) => int.Parse(val);
}
```

#### Converter Interface

Synchronizing properties with converters between the Model and the ViewModel.
The converters can also be applied to lists and "list to simpleType" mappings.

##### Model

```
namespace Demo.Models;

public class DemoModel
{
    public int Num { get; set; } = 25;
}
```

##### ViewModel

```
using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;

namespace Demo.ViewModels;

[DeepMap(typeof(DemoModel))]
public partial class DemoViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty(ConverterType = typeof(IntToStringConverter))]
    public partial string Num { get; set; }

    public class IntToStringConverter : IDeepMapPropertyConverter
    {
        public object Convert(object value) => value?.ToString()!;
        public object ConvertBack(object value) => (value is string input && int.TryParse(input, out int result)) ? result : null!;
    }
}

``` 

## Examples of use

### Undo and Redo with DeepCopy

```
public partial class PlanController
{
#if DEBUG
    private readonly bool IsHistoryEnabled = false;
#else
    private readonly bool IsHistoryEnabled = true;
#endif

    public PlanController()
    {
        var plan = Plan.New();
        if (IsHistoryEnabled)
        {
            history.Add(plan);
            CurrentPlan = plan.DeepCopy();
        }
        else
        {
            CurrentPlan = plan;
        }
    }

    private readonly List<Plan> history = [];

    private int historyPosition = 0;

    public Plan CurrentPlan { get; private set; }

    public bool CanUndo => IsHistoryEnabled && historyPosition > 0;

    public bool CanRedo => IsHistoryEnabled && historyPosition < history.Count - 1;

    public void Undo()
    {
        if (CanUndo)
        {
            CurrentPlan = history[--historyPosition].DeepCopy(); 
            OnUpdateVisual();
        }
    }

    public void Redo()
    {
        if (CanRedo)
        {
            CurrentPlan = history[++historyPosition].DeepCopy(); 
            OnUpdateVisual();
        }
    }

    private void Update()
    {
        if (!IsHistoryEnabled) return;

        // remove eveything behind historyPosition
        if (historyPosition < history.Count - 1)
        {
            history.RemoveRange(historyPosition + 1, history.Count - historyPosition - 1);
        }

        history.Add(CurrentPlan.DeepCopy());
        historyPosition = history.Count - 1;

    }
}
```


