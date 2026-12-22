namespace Clinic.Protocol.Framing;

/// <summary>
/// Frame types for custom TCP framing: [4-byte Big-Endian Length][1-byte FrameType][Payload].
/// </summary>
public enum FrameType : byte
{
    Json = 0x01,
    BinaryChunk = 0x02,
    Ping = 0x03,
    Pong = 0x04
}
