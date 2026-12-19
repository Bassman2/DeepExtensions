using DeepExtensions;

namespace DeepExtensionsGeneratorUnitTests.DeepDto.Models;

[DeepDto] 
[DeepDto("UserClassSummaryDto")] 
[DeepDto("UserRecordSummaryDto", AsRecord = true)] 
public partial class UserEntity : BaseEntity
{
    [DeepDtoIgnore("UserClassSummaryDto")]
    public string UserName { get; set; } = string.Empty;

    [DeepDtoProperty("UserClassSummaryDto", "MailAddress")] 
    public string Email { get; set; } = string.Empty;

    [DeepDtoIgnore] 
    public string PasswordHash { get; set; } = string.Empty;

    [DeepDtoIgnore("UserDto")] 
    public string FullName => $"{UserName} ({Email})";

    public AddressEntity? Address { get; set; }
}
