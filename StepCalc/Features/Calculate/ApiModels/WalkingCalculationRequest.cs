namespace StepCalc.Features.Calculate.ApiModels;

public abstract record WalkingCalculationRequest
{
    public decimal Height { get; init; }

    public string Gender { get; init; } = string.Empty;

    public string SystemOfMeasurement { get; init; } = string.Empty;

    public decimal? Speed { get; init; }
}
