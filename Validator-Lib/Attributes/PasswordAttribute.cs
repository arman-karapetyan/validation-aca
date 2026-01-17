namespace Validator_Lib.Attributes;

public sealed class PasswordAttribute : ValidationAttribute
{
    public PasswordAttribute()
    {
        ErrorMessage = "Password must contain upper, lower, digit and special character and greater than 8 characters.";
    }

    public override bool IsValid(object value)
    {
        if (value is not string s) return false;

        return s.Length >= 8 &&
               s.Any(char.IsUpper) &&
               s.Any(char.IsLower) &&
               s.Any(char.IsDigit) &&
               s.Any(ch => !char.IsLetterOrDigit(ch));
    }
}