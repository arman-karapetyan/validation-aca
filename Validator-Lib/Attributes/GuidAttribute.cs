namespace Validator_Lib.Attributes;

public sealed class GuidAttribute:ValidationAttribute
{
    public GuidAttribute()
    {
        ErrorMessage = "Invalid Guid.";
    }
    
    public override bool IsValid(object value)
    {
        return value is string str && Guid.TryParse(str, out _);
    }
}