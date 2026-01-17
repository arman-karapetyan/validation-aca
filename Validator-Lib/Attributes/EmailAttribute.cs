using System.Text.RegularExpressions;

namespace Validator_Lib.Attributes;

public sealed class EmailAttribute:ValidationAttribute
{
    private static readonly Regex _regex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    
    public EmailAttribute()
    {
        ErrorMessage = "Invalid email address.";
    }

    public override bool IsValid(object value) => value is string str && _regex.IsMatch(str);
}