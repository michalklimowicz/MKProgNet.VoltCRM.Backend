using VoltCRM.Domain.Common.Errors;

namespace VoltCRM.Domain.Common.Exceptions;

public class ValidationException : DomainException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(string message) : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(Dictionary<string, string[]> errors) 
        : base(ErrorMessages.ValidationFailed)
    {
        Errors = errors;
    }
}