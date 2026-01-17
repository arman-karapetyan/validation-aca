namespace Validator_Lib.Attributes;

public class MaxLengthAttribute:ValidationAttribute
{
    private readonly int _length;

    public MaxLengthAttribute(int length)
    {
        _length = length;
        ErrorMessage = $"Maximum length is {_length}.";
    }

    public override bool IsValid(object value)
    {
        return value is null || value.ToString()!.Length <= _length;
    }
}