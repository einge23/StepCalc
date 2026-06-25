using StepCalc.Api.Features.WalkingPad.Workouts;

namespace StepCalc.Api.Runtime;

public interface IWalkingPadWorkoutRuntime
{
    Task StartWorkoutAsync(
        int profileId,
        CancellationToken cancellationToken = default);

    public Task<int> StopWorkoutAsync(
        CancellationToken cancellationToken = default);
}
