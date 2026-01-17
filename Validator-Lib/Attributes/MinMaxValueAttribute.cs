namespace Validator_Lib.Attributes;

public sealed class MinMaxValueAttribute : ValidationAttribute
{
    private readonly double _min;
    private readonly double _max;

    public MinMaxValueAttribute(double min, double max)
    {
        _min = min;
        _max = max;

        ErrorMessage = $"Value must be between {_min} and {_max}.";
    }

    public override bool IsValid(object value)
    {
        if (value is not IConvertible convertible) return false;
        var v = convertible.ToDouble(null);
        return v >= _min && v <= _max;
    }
}