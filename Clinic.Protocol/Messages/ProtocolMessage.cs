using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinic.Protocol.Messages;

public static class ProtocolJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}

public static class MessageTypes
{
    public const string Request = "request";
    public const string Response = "response";
    public const string Push = "push";
}

public sealed class ProtocolMessage
{
    public string MessageId { get; set; } = Guid.NewGuid().ToString("N");
    public string? CorrelationId { get; set; }
    public string? IdempotencyKey { get; set; }
    public string Type { get; set; } = MessageTypes.Request;
    public string Action { get; set; } = string.Empty;
    public bool Ok { get; set; } = true;
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public JsonElement? Data { get; set; }

    public T? GetData<T>()
    {
        if (Data is null || Data.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            return default;

        return Data.Value.Deserialize<T>(ProtocolJson.Options);
    }

    public static ProtocolMessage CreateRequest<T>(
        string action,
        T payload,
        string? idempotencyKey = null)
    {
        var id = Guid.NewGuid().ToString("N");
        return new ProtocolMessage
        {
            MessageId = id,
            CorrelationId = id,
            IdempotencyKey = idempotencyKey,
            Type = MessageTypes.Request,
            Action = action,
            Ok = true,
            Data = payload is null ? null : JsonSerializer.SerializeToElement(payload, ProtocolJson.Options)
        };
    }

    public static ProtocolMessage CreateResponse<T>(
        string correlationId,
        string action,
        T payload)
    {
        return new ProtocolMessage
        {
            MessageId = Guid.NewGuid().ToString("N"),
            CorrelationId = correlationId,
            Type = MessageTypes.Response,
            Action = action,
            Ok = true,
            Data = payload is null ? null : JsonSerializer.SerializeToElement(payload, ProtocolJson.Options)
        };
    }

    public static ProtocolMessage CreateError(
        string correlationId,
        string action,
        string errorCode,
        string errorMessage)
    {
        return new ProtocolMessage
        {
            MessageId = Guid.NewGuid().ToString("N"),
            CorrelationId = correlationId,
            Type = MessageTypes.Response,
            Action = action,
            Ok = false,
            ErrorCode = errorCode,
            ErrorMessage = errorMessage
        };
    }

    public byte[] ToUtf8Bytes() => JsonSerializer.SerializeToUtf8Bytes(this, ProtocolJson.Options);

    public static ProtocolMessage FromUtf8Bytes(ReadOnlySpan<byte> bytes)
    {
        return JsonSerializer.Deserialize<ProtocolMessage>(bytes, ProtocolJson.Options)
            ?? throw new InvalidDataException("Decoded ProtocolMessage is null.");
    }
}
