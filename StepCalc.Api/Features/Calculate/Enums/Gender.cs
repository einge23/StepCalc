using System.Diagnostics.CodeAnalysis;

namespace StepCalc.Api.Features.Calculate.Enums;

public sealed class Gender
{
    public static readonly Gender Male = new("Male", 0.415m);
    public static readonly Gender Female = new("Female", 0.413m);
    
    public string Name { get; }
    public decimal StrideFactor { get; }

    private Gender(string name, decimal strideFactor)
    {
        Name = name;
        StrideFactor = strideFactor;
    }

    public static IEnumerable<Gender> All => [Male, Female];

    public static bool TryFromName(string? name, [NotNullWhen(true)] out Gender? gender)
    {
        gender = null!;
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        gender = All.FirstOrDefault(g => string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase));
        return gender is not null;
    }
}