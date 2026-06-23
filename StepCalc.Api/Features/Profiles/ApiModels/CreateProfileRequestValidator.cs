using FluentValidation;

namespace StepCalc.Api.Features.Profiles.ApiModels;

public sealed class CreateProfileRequestValidator : AbstractValidator<CreateProfileRequest>
{
    public CreateProfileRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.Gender)
            .NotEmpty()
            .Must(gender => gender is "Male" or "Female")
            .WithMessage("Gender must be Male or Female.");

        RuleFor(request => request.Height)
            .GreaterThan(0)
            .LessThanOrEqualTo(9999.99m);

        RuleFor(request => request.Weight)
            .GreaterThan(0)
            .LessThanOrEqualTo(9999.99m);

        RuleFor(request => request.SystemOfMeasure)
            .NotEmpty()
            .Must(systemOfMeasure => systemOfMeasure is "Metric" or "Imperial")
            .WithMessage("SystemOfMeasure must be Metric or Imperial.");
    }
}
