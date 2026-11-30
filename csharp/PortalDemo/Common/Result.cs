// Result<T> wraps any operation that can fail. Services return this instead
// of throwing exceptions for expected failures. Callers check IsSuccess.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public class Result
{
    public bool IsSuccess { get; protected set; }
    public string Error { get; protected set; }

    protected Result(bool isSuccess, string error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Ok() => new Result(true, string.Empty);
    public static Result Fail(string error) => new Result(false, error);
}

public class Result<T> : Result
{
    public T? Value { get; private set; }

    private Result(bool isSuccess, string error, T? value) : base(isSuccess, error)
    {
        Value = value;
    }

    public static Result<T> Ok(T value) => new Result<T>(true, string.Empty, value);
    public static new Result<T> Fail(string error) => new Result<T>(false, error, default);
}
