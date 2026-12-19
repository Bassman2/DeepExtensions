using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDto.Models;

[DeepDto] 
public partial class AddressEntity
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
