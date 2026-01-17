using Validator_Lib.Core;

namespace ValidatorUsageConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        var user = new User
        {
            Id = "590918f2-1b8e-4ba7-bcd5-c12f989aeb9b",
            Name = null,
            Email = "user@gmail.com",
            Password = "QqqqqQ1111#",
            Age = 25
        };

        var validator = new Validator();

        var result = validator.Validate(user);

        if (!result.IsValid)
        {
            foreach (ValidationError error in result.Errors)
            {
                Console.WriteLine(error);
            }
        }
        else
        {
            Console.WriteLine("Validation successful!");
        }
    }
}