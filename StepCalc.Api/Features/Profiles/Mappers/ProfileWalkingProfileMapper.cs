using StepCalc.Api.Features.Calculate.Dtos;
using StepCalc.Api.Features.Calculate.Enums;
using StepCalc.Api.Features.Profiles.Models;

namespace StepCalc.Api.Features.Profiles.Mappers;

public static class ProfileWalkingProfileMapper
{
    public static bool TryToWalkingProfile(
        Profile profile,
        decimal? speed,
        out WalkingProfileDto walkingProfile,
        out string? error)
    {
        walkingProfile = null!;

        if (profile.Height <= 0)
        {
            error = "Profile height must be greater than zero.";
            return false;
        }

        if (!Gender.TryFromName(profile.Gender, out var gender))
        {
            error = $"Unknown profile gender: '{profile.Gender}'";
            return false;
        }

        if (!SystemOfMeasurement.TryFromName(profile.SystemOfMeasure, out var systemOfMeasurement))
        {
            error = $"Unknown profile system of measure: '{profile.SystemOfMeasure}'";
            return false;
        }

        walkingProfile = new WalkingProfileDto
        {
            Height = profile.Height,
            Speed = speed,
            Gender = gender,
            SystemOfMeasurement = systemOfMeasurement
        };

        error = null;
        return true;
    }
}
