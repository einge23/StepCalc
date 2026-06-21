namespace StepCalc.Protocol.Models;

public sealed record WalkingPadRawPacket
{
    public required DateTimeOffset Timestamp { get; init; }

    public required string Source { get; init; }

    public required byte[] Data { get; init; }

    public required string Hex { get; init; }
}