namespace BuildingBlocks.Application.Results;

/// <summary>
/// Represents the result of an operation, which can be either a success or a failure, and
/// may contain an error if it is a failure.
/// </summary>
public class Result
{
    /// <summary>
    /// Indicates whether the result is a success or a failure.
    /// </summary>
    public bool IsSuccess { get; }
    /// <summary>
    /// Indicates whether the result is a failure, which is the opposite of IsSuccess.
    /// </summary>
    public bool IsFailure => !IsSuccess;
    /// <summary>
    /// Contains the error information if the result is a failure; otherwise, it is null.
    /// </summary>
    public Error? Error { get; }

    /// <summary>
    /// Initializes a new instance of the Result class with the specified success status and error information.
    /// </summary>
    /// <param name="isSuccess"></param>
    /// <param name="error"></param>
    protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }
    
    /// <summary>
    /// Creates a successful result with no error information.
    /// </summary>
    /// <returns></returns>
    public static Result Success() => new(true, null);
    /// <summary>
    /// Creates a failure result with the specified error information.
    /// </summary>
    /// <param name="error"></param>
    /// <returns></returns>
    public static Result Failure(Error error) => new(false, error);
}

/// <summary>
/// Represents the result of an operation that can either be a success with a value of type T or a failure
/// with an error.
/// </summary>
/// <typeparam name="T"></typeparam>
public class Result<T> : Result
{
    /// <summary>
    /// Contains the value of type T if the result is a success; otherwise, it is null.
    /// </summary>
    public T? Value { get; }

    private Result(T value) : base(true, null)
    {
        Value = value;
    }

    private Result(Error error) : base(false, error)
    {
    }

    /// <summary>
    /// Creates a successful result containing the specified value of type T.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Result<T> Success(T value) => new(value);
    /// <summary>
    /// Creates a failure result with the specified error information.
    /// </summary>
    /// <param name="error"></param>
    /// <returns></returns>
    public static new Result<T> Failure(Error error) => new(error);
}