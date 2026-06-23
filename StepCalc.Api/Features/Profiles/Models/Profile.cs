namespace StepCalc.Api.Features.Profiles.Models;

public sealed class Profile
{
    public int ProfileId { get; set; }

    public string Name { get; set; } = string.Empty;
    
    public string Gender { get; set; } = string.Empty;
    
    public decimal Height { get; set; }
    
    public decimal Weight { get; set; }
    
    public string SystemOfMeasure { get; set; } = string.Empty;
    
    public DateTimeOffset CreatedAt { get; set; }
}