using StepCalc.Api.Features.WalkingPad.Workouts;

namespace StepCalc.Api.Runtime;

public interface IWalkingPadWorkoutRuntime
{
    WalkingPadWorkoutSession? CurrentWorkout { get; }

    IReadOnlyList<WalkingPadWorkoutSession> CompletedWorkouts { get; }

    Task<WalkingPadWorkoutSession> StartWorkoutAsync(
        CancellationToken cancellationToken = default);

    Task<WalkingPadWorkoutSession> StopCurrentWorkoutAsync(
        CancellationToken cancellationToken = default);

    WalkingPadWorkoutSession? GetWorkout(Guid workoutId);
}
