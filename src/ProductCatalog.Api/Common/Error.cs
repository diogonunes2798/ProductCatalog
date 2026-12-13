namespace ProductCatalog.Api.Common;

public enum ErrorType { Validation, NotFound, Conflict }

public sealed record Error(ErrorType Type, string Message, string? Field = null)
{
    public static Error NotFound(string message) => new(ErrorType.NotFound, message);
    public static Error Conflict(string message) => new(ErrorType.Conflict, message);
    public static Error Validation(string field, string message) => new(ErrorType.Validation, message, field);
}