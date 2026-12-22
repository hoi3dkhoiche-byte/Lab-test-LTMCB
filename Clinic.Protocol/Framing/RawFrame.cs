namespace Clinic.Protocol.Framing;

public readonly record struct RawFrame(FrameType Type, byte[] Payload);
