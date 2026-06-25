using Microsoft.AspNetCore.Mvc;
using StepCalc.Api.Features.WalkingPad.Workouts.Models;
using StepCalc.Api.Features.WalkingPad.Workouts.Repositories;
using StepCalc.Api.Runtime;

namespace StepCalc.Api.Features.WalkingPad.Workouts;

[ApiController]
[Route("api/walkingpad/workouts")]
public sealed class WalkingPadWorkoutsController(
    IWalkingPadWorkoutRuntime workoutRuntime,
    IWorkoutsRepository workoutsRepository)
    : ControllerBase
{
    [HttpGet("profile/{profileId:int}")]
    public async Task<ActionResult<IReadOnlyList<Workout>>> GetWorkoutsByProfileId(
        int profileId,
        CancellationToken cancellationToken)
    {
        if (profileId <= 0)
        {
            return BadRequest(new
            {
                error = "ProfileId must be greater than zero."
            });
        }

        var workouts = await workoutsRepository.GetByProfileIdAsync(
            profileId,
            cancellationToken);

        return Ok(workouts);
    }

    [HttpGet("{workoutId:int}")]
    public async Task<ActionResult<WorkoutDetails>> GetWorkoutById(
        int workoutId,
        CancellationToken cancellationToken)
    {
        if (workoutId <= 0)
        {
            return BadRequest(new
            {
                error = "WorkoutId must be greater than zero."
            });
        }

        var workout = await workoutsRepository.GetByIdAsync(
            workoutId,
            cancellationToken);

        return workout is null
            ? NotFound()
            : Ok(workout);
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartWorkout(
        [FromBody] StartWalkingPadWorkoutRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ProfileId <= 0)
        {
            return BadRequest(new
            {
                error = "ProfileId must be greater than zero."
            });
        }

        try
        {
            await workoutRuntime.StartWorkoutAsync(
                request.ProfileId,
                cancellationToken);

            return Accepted();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                error = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                error = ex.Message
            });
        }
    }

    [HttpPost("current/stop")]
    public async Task<ActionResult<int>> StopCurrentWorkout(
        CancellationToken cancellationToken)
    {
        try
        {
            var workoutId = await workoutRuntime.StopWorkoutAsync(cancellationToken);

            return Ok(workoutId);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new
            {
                error = ex.Message
            });
        }
    }
}
