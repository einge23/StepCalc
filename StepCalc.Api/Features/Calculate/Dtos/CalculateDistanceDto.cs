namespace StepCalc.Api.Features.Calculate.Dtos;

public sealed record CalculateDistanceDto
{
    public decimal StepGoal { get; init; }

    public required WalkingProfileDto Profile { get; init; }
}
