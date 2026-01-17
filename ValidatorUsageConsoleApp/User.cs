using Validator_Lib.Attributes;

namespace ValidatorUsageConsoleApp;

public class User
{
    [Guid] public string Id { get; set; }
    [NotEmpty] [MaxLength(20)] public string Name { get; set; }
    [NotEmpty] [Email] public string Email { get; set; }
    [NotEmpty] [Password] public string Password { get; set; }
    [MinMaxValue(10, 90)] public int Age { get; set; }
}