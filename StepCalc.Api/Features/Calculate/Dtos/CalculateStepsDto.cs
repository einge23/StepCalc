namespace StepCalc.Api.Features.Calculate.Dtos;

public sealed record CalculateStepsDto
{
    public decimal Distance { get; init; }
    
    public required WalkingProfileDto Profile { get; init; }
}