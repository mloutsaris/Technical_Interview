namespace Shared.Models;

public class ServiceResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public int StatusCode { get; set; }
    public string ErrorCode { get; set; }
    public Exception Exception { get; set; }

    public static ServiceResult SuccessResult(string message = null, int statusCode = 200)
    {
        return new ServiceResult { Success = true, Message = message, StatusCode = statusCode };
    }

    public static ServiceResult FailureResult(string message, string errorCode = null, Exception exception = null, int statusCode = 400)
    {
        return new ServiceResult { Success = false, Message = message, ErrorCode = errorCode, Exception = exception, StatusCode = statusCode };
    }
}

public class ServiceResult<T> : ServiceResult
{
    public T Data { get; set; }

    public static ServiceResult<T> SuccessResult(T data = default, string message = null, int statusCode = 200)
    {
        return new ServiceResult<T> { Success = true, Message = message, Data = data, StatusCode = statusCode };
    }

    public static ServiceResult<T> FailureResult(string message, string errorCode = null, Exception exception = null, int statusCode = 400)
    {
        return new ServiceResult<T> { Success = false, Message = message, ErrorCode = errorCode, Exception = exception, StatusCode = statusCode };
    }
}
