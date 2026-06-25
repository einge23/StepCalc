namespace StepCalc.Api.Runtime.Models;

public sealed record CompletedWorkout
{
    public required int ProfileId { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public required DateTimeOffset EndedAt { get; init; }
    public required int DurationSeconds { get; init; }
    public required decimal TotalDistanceKm { get; init; }
    public required decimal TotalCalories { get; init; }
    public required int TotalSteps { get; init; }
    public required IReadOnlyList<CompletedWorkoutInterval> Intervals { get; init; }
}
