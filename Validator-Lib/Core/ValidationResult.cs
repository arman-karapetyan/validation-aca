namespace Validator_Lib.Core;

public sealed class ValidationResult
{
    public List<ValidationError> Errors { get; } = new List<ValidationError>();
    public bool IsValid => Errors.Count == 0;
}