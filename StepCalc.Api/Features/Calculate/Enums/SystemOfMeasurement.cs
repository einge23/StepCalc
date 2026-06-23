using System.Diagnostics.CodeAnalysis;
using StepCalc.Api.Features.Calculate.Constants;

namespace StepCalc.Api.Features.Calculate.Enums;

public sealed class SystemOfMeasurement
{
    public static readonly SystemOfMeasurement Imperial = new(
        "Imperial",
        CalculateConstants.InchesPerMile,
        1m);
    
    public static readonly SystemOfMeasurement Metric = new(
        "Metric",
        CalculateConstants.CentimetersPerKilometer,
        1m / CalculateConstants.KilometersPerMile);
    
    public string Name { get; }
    
    public decimal HeightUnitsPerDistanceUnit { get; }
    
    public decimal MilesPerHourPerSpeedUnit { get; }

    private SystemOfMeasurement(
        string name,
        decimal heightUnitsPerDistanceUnit,
        decimal milesPerHourPerSpeedUnit)
    {
        Name = name;
        HeightUnitsPerDistanceUnit = heightUnitsPerDistanceUnit;
        MilesPerHourPerSpeedUnit = milesPerHourPerSpeedUnit;
    }
    
    public decimal ConvertSpeedToMilesPerHour(decimal speed) =>
        speed * MilesPerHourPerSpeedUnit;

    public static IEnumerable<SystemOfMeasurement> All => [Imperial, Metric];
    
    public static bool TryFromName(string? name, [NotNullWhen(true)] out SystemOfMeasurement? systemOfMeasurement)
    {
        systemOfMeasurement = null!;
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        systemOfMeasurement = All.FirstOrDefault(g => string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase));
        return systemOfMeasurement is not null;
    }
}