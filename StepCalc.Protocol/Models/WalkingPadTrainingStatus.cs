namespace StepCalc.Protocol.Models;

public sealed record WalkingPadTrainingStatus
{
    public required DateTimeOffset Timestamp { get; init; }

    public required byte StatusCode { get; init; }

    public byte? Extra { get; init; }

    public required string RawHex { get; init; }
}