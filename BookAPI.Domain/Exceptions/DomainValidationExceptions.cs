namespace BookAPI.Domain.Exceptions;

public abstract class DomainValidationException : Exception
{
    protected DomainValidationException(string message) : base(message) { }

    public sealed class RequiredValueException : DomainValidationException
    {
        public RequiredValueException(string entityName, string propertyName)
            : base($"{entityName}.{propertyName} is required.") { }
    }

    public sealed class MaxLengthException : DomainValidationException
    {
        public MaxLengthException(string entityName, string propertyName, int maxLength, int actualLength)
            : base($"{entityName}.{propertyName} exceeds max length {maxLength}. Actual: {actualLength}.") { }
    }

    public sealed class InvalidDateException : DomainValidationException
    {
        public InvalidDateException(string entityName, string propertyName, DateOnly value)
            : base($"{entityName}.{propertyName} has invalid date '{value}'.") { }
    }

}