namespace StepCalc.Api.Features.WalkingPad.Workouts;

public sealed record WalkingPadWorkoutSession
{
    public required Guid Id { get; init; }

    public required WalkingPadWorkoutState State { get; init; }

    public required DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? EndedAt { get; init; }

    public required IReadOnlyList<WalkingPadWorkoutInterval> Intervals { get; init; }

    public required TimeSpan TotalTime { get; init; }

    public required decimal TotalDistanceKm { get; init; }

    public decimal TotalDistanceMiles => TotalDistanceKm * 0.621371m;

    public required decimal TotalCalories { get; init; }
}
