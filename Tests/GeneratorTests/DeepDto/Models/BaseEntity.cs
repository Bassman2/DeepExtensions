using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDto.Models;

public abstract class BaseEntity
{
    public Guid Id { get; set; }

    [DeepDtoIgnore] // Nie in irgendeinem DTO ausgeben
    public DateTime InternalSyncTimestamp { get; set; }
}
