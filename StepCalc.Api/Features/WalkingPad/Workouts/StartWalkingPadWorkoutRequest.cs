namespace StepCalc.Api.Features.WalkingPad.Workouts;

public sealed record StartWalkingPadWorkoutRequest
{
    public required int ProfileId { get; init; }
}
