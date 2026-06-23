using StepCalc.Api.Features.Calculate.Constants;
using StepCalc.Api.Features.Calculate.Dtos;

namespace StepCalc.Api.Features.Calculate.Services;

public sealed class CalculateStepsStepsService
    : ICalculateStepsService
{
    public decimal CalculateSteps(CalculateStepsDto dto)
    {
        var strideLength = CalculateStrideLength(dto.Profile);
        var distance = dto.Distance * dto.Profile.SystemOfMeasurement.HeightUnitsPerDistanceUnit;
        
        return distance / strideLength;
    }

    public decimal CalculateDistance(CalculateDistanceDto dto)
    {
        var strideLength = CalculateStrideLength(dto.Profile);
        
        return dto.StepGoal * strideLength
            / dto.Profile.SystemOfMeasurement.HeightUnitsPerDistanceUnit;
    }

    private static decimal CalculateStrideLength(WalkingProfileDto profile)
    {
        var strideFactor = profile.Speed is { } speed
            ? CalculateConstants.BaseStrideFactor
              + CalculateConstants.StrideFactorPerMilePerHour
              * profile.SystemOfMeasurement.ConvertSpeedToMilesPerHour(speed)
            : profile.Gender.StrideFactor;
        
        return profile.Height * strideFactor;
    }
}