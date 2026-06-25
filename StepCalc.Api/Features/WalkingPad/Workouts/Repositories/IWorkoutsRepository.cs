using StepCalc.Api.Features.WalkingPad.Workouts.Models;
using StepCalc.Api.Runtime.Models;

namespace StepCalc.Api.Features.WalkingPad.Workouts.Repositories;

public interface IWorkoutsRepository
{
    Task<IReadOnlyList<Workout>> GetByProfileIdAsync(
        int profileId,
        CancellationToken cancellationToken = default);

    Task<WorkoutDetails?> GetByIdAsync(
        int workoutId,
        CancellationToken cancellationToken = default);

    Task<int> SaveCompletedWorkoutAsync(
        CompletedWorkout workout,
        CancellationToken cancellationToken = default);
}
