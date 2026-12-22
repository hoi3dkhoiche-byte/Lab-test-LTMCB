using System.Buffers.Binary;

namespace Clinic.Protocol.Framing;

/// <summary>
/// Custom TCP length-prefixed framing codec:
/// [4-byte Big-Endian PayloadLength][1-byte FrameType][PayloadBytes]
/// </summary>
public static class FrameCodec
{
    public const int HeaderSize = 5; // 4-byte length + 1-byte type
    public const int MaxPayloadSize = 16 * 1024 * 1024; // 16 MB safety guard

    public static async Task WriteFrameAsync(
        Stream stream,
        FrameType type,
        ReadOnlyMemory<byte> payload,
        CancellationToken ct = default)
    {
        if (payload.Length > MaxPayloadSize)
            throw new InvalidDataException($"Frame payload length {payload.Length} exceeds limit {MaxPayloadSize}.");

        var header = new byte[HeaderSize];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0, 4), payload.Length);
        header[4] = (byte)type;

        await stream.WriteAsync(header, ct).ConfigureAwait(false);
        if (!payload.IsEmpty)
        {
            await stream.WriteAsync(payload, ct).ConfigureAwait(false);
        }
        await stream.FlushAsync(ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the next complete frame from the stream. Returns null on clean EOF.
    /// </summary>
    public static async Task<RawFrame?> ReadFrameAsync(Stream stream, CancellationToken ct = default)
    {
        var header = new byte[HeaderSize];
        var readFirst = await ReadExactOrEofAsync(stream, header, ct).ConfigureAwait(false);
        if (!readFirst)
            return null;

        var payloadLength = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(0, 4));
        if (payloadLength < 0 || payloadLength > MaxPayloadSize)
            throw new InvalidDataException($"Invalid frame payload length: {payloadLength}.");

        var frameType = (FrameType)header[4];
        if (!Enum.IsDefined(frameType))
            throw new InvalidDataException($"Unknown frame type byte: 0x{header[4]:X2}.");

        if (payloadLength == 0)
            return new RawFrame(frameType, Array.Empty<byte>());

        var payload = new byte[payloadLength];
        await stream.ReadExactlyAsync(payload, ct).ConfigureAwait(false);
        return new RawFrame(frameType, payload);
    }

    private static async Task<bool> ReadExactOrEofAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        var offset = 0;
        while (offset < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(offset, buffer.Length - offset), ct).ConfigureAwait(false);
            if (read == 0)
            {
                if (offset == 0)
                    return false; // clean EOF between frames
                throw new EndOfStreamException("Connection closed unexpectedly mid-frame header.");
            }
            offset += read;
        }
        return true;
    }
}
