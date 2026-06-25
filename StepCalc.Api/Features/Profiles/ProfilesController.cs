using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using StepCalc.Api.Features.Profiles.ApiModels;
using StepCalc.Api.Features.Profiles.Repositories;

namespace StepCalc.Api.Features.Profiles;

[ApiController]
[Route("profiles")]
public sealed class ProfilesController(
    IProfilesRepository profilesRepository,
    IValidator<CreateProfileRequest> createProfileRequestValidator)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Models.Profile>>> GetProfiles(
        CancellationToken cancellationToken = default)
    {
        var profiles = await profilesRepository.GetAllAsync(cancellationToken);

        return Ok(profiles);
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreateProfile(
        [FromBody] CreateProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await createProfileRequestValidator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var profileId = await profilesRepository.CreateAsync(request, cancellationToken);

        return Created($"/profiles/{profileId}", profileId);
    }
}
