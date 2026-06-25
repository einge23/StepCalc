using StepCalc.Api.Runtime.Models;

namespace StepCalc.Api.Features.WalkingPad.Workouts.Repositories;

public interface IWorkoutsRepository
{
    Task<int> SaveCompletedWorkoutAsync(
        CompletedWorkout workout,
        CancellationToken cancellationToken = default);
}