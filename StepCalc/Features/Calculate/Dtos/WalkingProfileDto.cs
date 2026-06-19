using StepCalc.Features.Calculate.Enums;

namespace StepCalc.Features.Calculate.Dtos;

public sealed record WalkingProfileDto
{
    public decimal Height { get; init; }

    public required Gender Gender { get; init; }

    public required SystemOfMeasurement SystemOfMeasurement { get; init; }

    public decimal? Speed { get; init; }
}
