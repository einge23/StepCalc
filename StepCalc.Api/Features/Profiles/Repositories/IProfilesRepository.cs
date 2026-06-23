using StepCalc.Api.Features.Profiles.ApiModels;
using StepCalc.Api.Features.Profiles.Models;

namespace StepCalc.Api.Features.Profiles.Repositories;

public interface IProfilesRepository
{
    Task<Profile?> GetByIdAsync(int profileId, CancellationToken cancellationToken = default);
    
    Task<int> CreateAsync(CreateProfileRequest request, CancellationToken cancellationToken = default);
}