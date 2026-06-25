namespace StepCalc.Api.Runtime.Models;

public sealed record ActiveWorkoutSnapshot
{
    public required int ProfileId { get; init; }

    public required DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? EndedAt { get; init; }

    public required int DurationSeconds { get; init; }

    public required decimal TotalDistanceKm { get; init; }

    public decimal TotalDistanceMiles => TotalDistanceKm * 0.621371m;

    public required decimal TotalCalories { get; init; }

    public required int EstimatedSteps { get; init; }

    public required IReadOnlyList<ActiveWorkoutIntervalSnapshot> Intervals { get; init; }
}
