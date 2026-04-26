namespace BookAPI.Application.Common;

public record Result<T>(T? Value, bool IsSuccess, string? ErrorMessage = null, ErrorType ErrorType = ErrorType.None)
{
    public static Result<T> Success(T value) => new(value, true);
    public static Result<T> Failure(string message, ErrorType type) => new(default, false, message, type);
    public static Result<T> NotFound(string type, Guid id) => Failure($"{type} with ID {id} was not found.", ErrorType.NotFound);
    public static Result<T> Invalid(string message) => Failure(message, ErrorType.Validation);
    public static Result<T> Conflict(string message = "Could not save changes.") => Failure(message, ErrorType.Conflict);
}

public record Result(bool IsSuccess, string? ErrorMessage = null, ErrorType ErrorType = ErrorType.None)
{
    public static Result Success() => new(true);
    public static Result Failure(string message = "Something went wrong.", ErrorType type = ErrorType.Failure) => new(false, message, type);

    public static Result NotFound(string type, Guid id)
        => Failure($"{type} with ID {id} was not found.", ErrorType.NotFound);

    public static Result Invalid(string message) => Failure(message, ErrorType.Validation);

    public static Result Conflict(string message = "Could not save changes.")
        => Failure(message, ErrorType.Conflict);
}

public enum ErrorType { None, NotFound, Validation, Conflict, Failure }