using System.Buffers.Binary;

namespace Clinic.Protocol.Framing;

/// <summary>
/// Binary chunk payload layout:
/// [16-byte TransferId GUID][4-byte Big-Endian ChunkIndex][Raw file bytes (<= 65536 bytes)]
/// </summary>
public static class BinaryChunkFrame
{
    public const int HeaderSize = 16 + 4; // 16-byte GUID + 4-byte int chunk index
    public const int MaxChunkSize = 64 * 1024; // 64 KB

    public static byte[] Pack(Guid transferId, int chunkIndex, ReadOnlySpan<byte> data)
    {
        if (data.Length > MaxChunkSize)
            throw new ArgumentOutOfRangeException(nameof(data), $"Chunk data cannot exceed {MaxChunkSize} bytes.");

        var buffer = new byte[HeaderSize + data.Length];
        transferId.TryWriteBytes(buffer.AsSpan(0, 16));
        BinaryPrimitives.WriteInt32BigEndian(buffer.AsSpan(16, 4), chunkIndex);
        data.CopyTo(buffer.AsSpan(HeaderSize));
        return buffer;
    }

    public static (Guid TransferId, int ChunkIndex, ReadOnlyMemory<byte> Data) Unpack(ReadOnlyMemory<byte> payload)
    {
        if (payload.Length < HeaderSize)
            throw new InvalidDataException($"BinaryChunk payload too short: {payload.Length} bytes.");

        var transferId = new Guid(payload.Span.Slice(0, 16));
        var chunkIndex = BinaryPrimitives.ReadInt32BigEndian(payload.Span.Slice(16, 4));
        var data = payload.Slice(HeaderSize);
        return (transferId, chunkIndex, data);
    }
}
