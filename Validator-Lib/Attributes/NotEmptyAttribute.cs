namespace Validator_Lib.Attributes;

public sealed class NotEmptyAttribute:ValidationAttribute
{
    public NotEmptyAttribute()
    {
        ErrorMessage = "Value cannot be empty.";
    }
    
    public override bool IsValid(object value)
    {
        return value is string str && !string.IsNullOrWhiteSpace(str);
    }
}