namespace StepCalc.Protocol.Models;

public sealed record WalkingPadStatus
{
    public required DateTimeOffset Timestamp { get; init; }
    
    public required decimal SpeedKmh { get; init; }

    public decimal SpeedMph => SpeedKmh * 0.621371m;

    public TimeSpan? ElapsedTime { get; init; }

    public decimal? DistanceKm { get; init; }

    public decimal? DistanceMiles =>
        DistanceKm * 0.621371m;

    public int? Steps { get; init; }

    public int? Calories { get; init; }

    public bool IsMoving => SpeedKmh > 0;

    public ushort Flags { get; init; }

    public required string RawHex { get; init; }
}