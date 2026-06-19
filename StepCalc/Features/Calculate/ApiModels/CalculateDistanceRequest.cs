namespace StepCalc.Features.Calculate.ApiModels;

public sealed record CalculateDistanceRequest : WalkingCalculationRequest
{
    public decimal StepGoal { get; init; }
}
