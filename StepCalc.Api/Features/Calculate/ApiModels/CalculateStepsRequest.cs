namespace StepCalc.Api.Features.Calculate.ApiModels;

public sealed record CalculateStepsRequest : WalkingCalculationRequest
{
    public decimal Distance { get; init; }
}