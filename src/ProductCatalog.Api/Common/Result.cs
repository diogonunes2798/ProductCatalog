namespace ProductCatalog.Api.Common;

public sealed class Result<T>
{
    private Result(T value) { Value = value; IsSuccess = true; }
    private Result(Error error) { Error = error; }

    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }

    public static implicit operator Result<T>(T value) => new(value);
    public static implicit operator Result<T>(Error error) => new(error);
}