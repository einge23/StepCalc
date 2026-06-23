using Microsoft.AspNetCore.Mvc;
using StepCalc.Api.Runtime;

namespace StepCalc.Api.Features.WalkingPad.Workouts;

[ApiController]
[Route("api/walkingpad/workouts")]
public sealed class WalkingPadWorkoutsController(IWalkingPadWorkoutRuntime workoutRuntime)
    : ControllerBase
{
    [HttpPost("start")]
    public async Task<ActionResult<WalkingPadWorkoutSession>> StartWorkout(
        CancellationToken cancellationToken)
    {
        try
        {
            var workout = await workoutRuntime.StartWorkoutAsync(cancellationToken);

            return Ok(workout);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                error = ex.Message
            });
        }
    }

    [HttpPost("current/stop")]
    public async Task<ActionResult<WalkingPadWorkoutSession>> StopCurrentWorkout(
        CancellationToken cancellationToken)
    {
        try
        {
            var workout = await workoutRuntime.StopCurrentWorkoutAsync(cancellationToken);

            return Ok(workout);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new
            {
                error = ex.Message
            });
        }
    }

    [HttpGet("current")]
    public ActionResult<WalkingPadWorkoutSession> GetCurrentWorkout()
    {
        var workout = workoutRuntime.CurrentWorkout;

        return workout is null
            ? NotFound()
            : Ok(workout);
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<WalkingPadWorkoutSession>> GetCompletedWorkouts()
    {
        return Ok(workoutRuntime.CompletedWorkouts);
    }

    [HttpGet("{workoutId:guid}")]
    public ActionResult<WalkingPadWorkoutSession> GetWorkout(Guid workoutId)
    {
        var workout = workoutRuntime.GetWorkout(workoutId);

        return workout is null
            ? NotFound()
            : Ok(workout);
    }
}
