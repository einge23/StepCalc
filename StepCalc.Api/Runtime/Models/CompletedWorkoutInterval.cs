namespace StepCalc.Api.Runtime.Models;

public sealed record CompletedWorkoutInterval
{
    public required DateTimeOffset StartedAt { get; init; }
    public required DateTimeOffset EndedAt { get; init; }
    public required int DurationSeconds { get; init; }
    public required decimal SpeedKmh { get; init; }
    public required decimal DistanceKm { get; init; }
}