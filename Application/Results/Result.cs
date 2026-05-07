namespace Application.Results;

public enum ErrorType
{
    None,
    Validation,
    NotFound,
    Conflict
}

public class Result<T>
{
    private Result(bool isSuccess, T? value, string? error, ErrorType errorType)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public string? Error { get; }
    public ErrorType ErrorType { get; }

    public static Result<T> Success(T value) => new(true, value, null, ErrorType.None);
    public static Result<T> Failure(string error, ErrorType errorType = ErrorType.Validation) =>
        new(false, default, error, errorType);

    public static Result<T> NotFound(string error) => Failure(error, ErrorType.NotFound);
    public static Result<T> Conflict(string error) => Failure(error, ErrorType.Conflict);
}


