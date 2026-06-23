namespace StepCalc.Api.Features.Profiles.ApiModels;

public sealed record CreateProfileRequest
{
    public string Name { get; set; } = string.Empty;
    
    public string Gender { get; set; } = string.Empty;
    
    public decimal Height { get; set; }
    
    public decimal Weight { get; set; }
    
    public string SystemOfMeasure { get; set; } = string.Empty;
}