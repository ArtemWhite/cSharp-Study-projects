namespace Lab5.Domain.ValueObjects.Results;

public class OperationResult<T>
{
    public bool IsSuccess { get; }

    public T? Data { get; }

    public string? ErrorMessage { get; }

    private OperationResult(bool isSuccess, T? data, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
    }

    public static OperationResult<T> Success(T data) => new(true, data, null);

    public static OperationResult<T> Failure(string errorMessage) => new(false, default, errorMessage);
}