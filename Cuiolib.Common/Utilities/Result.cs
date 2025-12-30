using Cuiolib.Common.Exceptions;

namespace Cuiolib.Common.Utilities;

public class Result
{
    protected Result(Ex ex) => Ex = ex;
    protected Result() => IsSuccess = true;

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Ex? Ex { get; }

    public void ThrowIfEx()
    {
        if (Ex != null)
            throw Ex;
    }

    public static Result Success() => new();
    public static implicit operator Result(Ex error) => new(error);
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    Result(T value) : base() => Value = value;
    Result(Ex ex) : base(ex) { }

    public static implicit operator Result<T>(T value) => new(value);
    public static implicit operator Result<T>(Ex ex) => new(ex);
}