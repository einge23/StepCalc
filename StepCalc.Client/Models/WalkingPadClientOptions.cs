namespace StepCalc.Client.Models;

public sealed record WalkingPadClientOptions
{
    public TimeSpan PollingInterval { get; init; } = TimeSpan.FromSeconds(1);
}