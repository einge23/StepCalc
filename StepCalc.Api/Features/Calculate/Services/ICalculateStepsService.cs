using StepCalc.Api.Features.Calculate.Dtos;

namespace StepCalc.Api.Features.Calculate.Services;

public interface ICalculateStepsService
{
    decimal CalculateSteps(CalculateStepsDto dto);
    
    decimal CalculateDistance(CalculateDistanceDto dto);
}