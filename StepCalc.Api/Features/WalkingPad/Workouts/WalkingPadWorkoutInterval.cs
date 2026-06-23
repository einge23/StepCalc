namespace StepCalc.Api.Features.WalkingPad.Workouts;

public sealed record WalkingPadWorkoutInterval
{
    public required Guid Id { get; init; }

    public required DateTimeOffset StartedAt { get; init; }

    public DateTimeOffset? EndedAt { get; init; }

    public required decimal SpeedKmh { get; init; }

    public required TimeSpan Duration { get; init; }

    public required decimal DistanceKm { get; init; }

    public required decimal Calories { get; init; }
}
