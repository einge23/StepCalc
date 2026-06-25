namespace StepCalc.Api.Features.WalkingPad.Workouts.Models;

public sealed class WorkoutDetails
{
    public int WorkoutId { get; init; }

    public int ProfileId { get; init; }

    public string WorkoutState { get; init; } = string.Empty;

    public DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? EndedAt { get; init; }

    public int DurationSeconds { get; init; }

    public decimal SpeedKmh { get; init; }

    public decimal DistanceKm { get; init; }

    public decimal TotalDistanceKm { get; init; }

    public decimal TotalCalories { get; init; }

    public int TotalSteps { get; init; }

    public required IReadOnlyList<WorkoutInterval> Intervals { get; init; }
}
