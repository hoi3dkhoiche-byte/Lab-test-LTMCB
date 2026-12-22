namespace Clinic.Client.Network;

public enum ConnectionState
{
    Disconnected,
    Connecting,
    Connected,
    Reconnecting
}

public sealed class ApiResult<T>
{
    public bool Ok { get; init; }
    public T? Data { get; init; }
    public string? ErrorCode { get; init; }
    public string? ErrorMessage { get; init; }
    public bool IsNetworkError { get; init; }

    public static ApiResult<T> Success(T? data) => new() { Ok = true, Data = data };

    public static ApiResult<T> Failure(string? errorCode, string? errorMessage, bool isNetworkError = false) => new()
    {
        Ok = false,
        ErrorCode = errorCode,
        ErrorMessage = errorMessage,
        IsNetworkError = isNetworkError
    };
}
