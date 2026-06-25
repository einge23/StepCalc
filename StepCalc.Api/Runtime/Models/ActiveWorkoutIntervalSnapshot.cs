namespace StepCalc.Api.Runtime.Models;

public sealed record ActiveWorkoutIntervalSnapshot
{
    public required DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? EndedAt { get; init; }

    public required int DurationSeconds { get; init; }

    public required decimal SpeedKmh { get; init; }

    public decimal SpeedMph => SpeedKmh * 0.621371m;

    public required decimal DistanceKm { get; init; }

    public decimal DistanceMiles => DistanceKm * 0.621371m;
}
