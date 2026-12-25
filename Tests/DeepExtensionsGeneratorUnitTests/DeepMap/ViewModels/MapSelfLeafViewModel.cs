using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;
using DeepExtensionsGeneratorUnitTests.DeepMap.Models;

namespace DeepExtensionsGeneratorUnitTests.DeepMap.ViewModels;

[DeepMapAttribute(typeof(MapSelfLeafModel))]
public partial class MapSelfLeafViewModel : ObservableObject
{
    [ObservableProperty]
    [DeepMapProperty]
    public partial string Name { get; set; }
}
