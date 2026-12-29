namespace Arna.Aluminium.Extrusion.Share.Models;

public class Result
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }
    public List<string> Errors { get; set; } = new();

    public static Result Success(string message = "Operation completed successfully.") =>
        new() { IsSuccess = true, Message = message };

    public static Result Failure(string error, string? errorCode = null) =>
        new() { IsSuccess = false, Message = error, ErrorCode = errorCode, Errors = new List<string> { error } };

    public static Result Failure(List<string> errors) =>
        new() { IsSuccess = false, Message = "Validation failed.", Errors = errors };

    public static Result Failure(List<string> errors, string message, string? errorCode = null) =>
        new() { IsSuccess = false, Message = message, ErrorCode = errorCode, Errors = errors };
}

public class Result<T> : Result
{
    public T? Data { get; set; }

    public static Result<T> Success(T data, string message = "Operation completed successfully.") =>
        new() { IsSuccess = true, Data = data, Message = message };

    public new static Result<T> Failure(string error, string? errorCode = null) =>
        new() { IsSuccess = false, Message = error, ErrorCode = errorCode, Errors = new List<string> { error } };

    public new static Result<T> Failure(List<string> errors) =>
        new() { IsSuccess = false, Message = "Validation failed.", Errors = errors };

    public new static Result<T> Failure(List<string> errors, string message, string? errorCode = null) =>
        new() { IsSuccess = false, Message = message, ErrorCode = errorCode, Errors = errors };
}
