namespace StepCalc.Api.Features.Calculate.ApiModels;

public abstract record WalkingCalculationRequest
{
    public int ProfileId { get; init; }

    public decimal? Speed { get; init; }
}
