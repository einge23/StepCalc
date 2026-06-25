using Dapper;
using StepCalc.Api.Data;
using StepCalc.Api.Features.Profiles.ApiModels;
using StepCalc.Api.Features.Profiles.Models;

namespace StepCalc.Api.Features.Profiles.Repositories;

public sealed class ProfilesRepository(IDbConnectionFactory dbConnectionFactory)
    : IProfilesRepository
{
    public async Task<IReadOnlyList<Profile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           SELECT
                            ProfileId,
                            Name,
                            Gender,
                            Height,
                            Weight,
                            SystemOfMeasure,
                            CreatedAt
                           FROM profile.Profiles
                           ORDER BY Name, ProfileId;
                           """;

        await using var connection =
            await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            cancellationToken: cancellationToken);

        var profiles = await connection.QueryAsync<Profile>(command);

        return profiles.ToArray();
    }

    public async Task<Profile?> GetByIdAsync(int profileId, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           SELECT
                            ProfileId,
                            Name,
                            Gender,
                            Height,
                            Weight,
                            SystemOfMeasure,
                            CreatedAt
                           FROM profile.Profiles
                           WHERE ProfileId = @ProfileId;
                           """;

        await using var connection =
            await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            new { ProfileId = profileId },
            cancellationToken: cancellationToken);
        
        return await connection.QuerySingleOrDefaultAsync<Profile>(command);
    }

    public async Task<int> CreateAsync(CreateProfileRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
                           INSERT INTO profile.Profiles
                           (
                               Name,
                               Gender,
                               Height,
                               Weight,
                               SystemOfMeasure
                           )
                           OUTPUT INSERTED.ProfileId
                           VALUES
                           (
                               @Name,
                               @Gender,
                               @Height,
                               @Weight,
                               @SystemOfMeasure
                           );
                           """;

        var command = new CommandDefinition(
            sql,
            new
            {
                request.Name,
                request.Gender,
                request.Height,
                request.Weight,
                request.SystemOfMeasure
            },
            cancellationToken: cancellationToken);
        
        await using var connection =
            await dbConnectionFactory.OpenConnectionAsync(cancellationToken);
        
        return await connection.QuerySingleAsync<int>(command);
    }
}
