namespace OnDuty.Application.Core;

public class Result<T>
{
    private Result(Error error)
    {
        Error = error;
    }

    private Result(T value)
    {
        _value = value;
    }

    private readonly T? _value;

    public T Value
    {
        get
        {
            if (!IsSuccess)
            {
                throw new InvalidOperationException("A failed result has no value.");
            }

            return _value!;
        }
    }

    public bool IsSuccess => Error is null;

    public Error? Error { get; }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value);
    }

    public static Result<T> Failure(Error error)
    {
        return new Result<T>(error);
    }
}
