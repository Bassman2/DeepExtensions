using CommunityToolkit.Mvvm.ComponentModel;
using DeepExtensions;
using DeepExtensionsGeneratorUnitTests.Models;
using System.Collections.ObjectModel;

namespace DeepExtensionsGeneratorUnitTests.ViewModels;

[DeepMap(typeof(List<MapSelfLeafModel>))]
public partial class MapSelfSectionViewModel : ObservableObject
{
    //[DeepMapProperty]
    [DeepMapListProperty]
    public ObservableCollection<MapSelfLeafViewModel> Items { get; set; } = [];       
}
