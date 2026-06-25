using Microsoft.AspNetCore.Mvc;
using StepCalc.Api.Features.Calculate.ApiModels;
using StepCalc.Api.Features.Calculate.Dtos;
using StepCalc.Api.Features.Calculate.Services;
using StepCalc.Api.Features.Profiles.Mappers;
using StepCalc.Api.Features.Profiles.Repositories;

namespace StepCalc.Api.Features.Calculate;

[ApiController]
[Route("calculate")]
public sealed class CalculateController(
    ICalculateStepsService calculateStepsService,
    IProfilesRepository profilesRepository)
    : ControllerBase
{
    [HttpPost]
    [Route("steps")]
    public async Task<IActionResult> CalculateSteps(
        [FromBody] CalculateStepsRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Distance <= 0)
        {
            return BadRequest("Distance must be greater than zero.");
        }

        var profileResult = await TryCreateWalkingProfileAsync(
            request,
            cancellationToken);

        if (profileResult.Result is not null)
        {
            return profileResult.Result;
        }

        var dto = new CalculateStepsDto
        {
            Distance = request.Distance,
            Profile = profileResult.Value!
        };

        return Ok(calculateStepsService.CalculateSteps(dto));
    }

    [HttpPost]
    [Route("distance")]
    public async Task<IActionResult> CalculateDistance(
        [FromBody] CalculateDistanceRequest request,
        CancellationToken cancellationToken)
    {
        if (request.StepGoal <= 0)
        {
            return BadRequest("Step goal must be greater than zero.");
        }

        var profileResult = await TryCreateWalkingProfileAsync(
            request,
            cancellationToken);

        if (profileResult.Result is not null)
        {
            return profileResult.Result;
        }

        var dto = new CalculateDistanceDto
        {
            StepGoal = request.StepGoal,
            Profile = profileResult.Value!
        };

        return Ok(calculateStepsService.CalculateDistance(dto));
    }

    private async Task<ActionResult<WalkingProfileDto>> TryCreateWalkingProfileAsync(
        WalkingCalculationRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ProfileId <= 0)
        {
            return BadRequest("ProfileId must be greater than zero.");
        }

        if (request.Speed is <= 0)
        {
            return BadRequest("Speed must be greater than zero when provided.");
        }

        var profile = await profilesRepository.GetByIdAsync(
            request.ProfileId,
            cancellationToken);

        if (profile is null)
        {
            return NotFound($"Profile with id {request.ProfileId} was not found.");
        }

        if (!ProfileWalkingProfileMapper.TryToWalkingProfile(
                profile,
                request.Speed,
                out var walkingProfile,
                out var error))
        {
            return BadRequest(error);
        }

        return walkingProfile;
    }
}
