using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;
using DeepExtensionsGeneratorUnitTests.DeepMap.Models;
using System.Collections.ObjectModel;

namespace DeepExtensionsGeneratorUnitTests.DeepMap.ViewModels;

[DeepMap(typeof(List<MapSelfLeafModel>))]
public partial class MapSelfSectionViewModel : ObservableObject
{
    //[DeepMapProperty]
    [DeepMapListProperty]
    public ObservableCollection<MapSelfLeafViewModel> Items { get; set; } = [];       
}
