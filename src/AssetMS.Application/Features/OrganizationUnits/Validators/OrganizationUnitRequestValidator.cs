using AssetMS.Application.Features.OrganizationUnits.DTOs;
using FluentValidation;

namespace AssetMS.Application.Features.OrganizationUnits.Validators;

public class CreateOrganizationUnitRequestValidator : AbstractValidator<CreateOrganizationUnitRequest>
{
    public CreateOrganizationUnitRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required.")
            .MaximumLength(50)
            .Matches(@"^[A-Z0-9\-_]+$").WithMessage("Code must contain only uppercase letters, numbers, hyphens, or underscores.");

        RuleFor(x => x.Description)
            .MaximumLength(500).When(x => x.Description != null);
    }
}

public class UpdateOrganizationUnitRequestValidator : AbstractValidator<UpdateOrganizationUnitRequest>
{
    public UpdateOrganizationUnitRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required.")
            .MaximumLength(50)
            .Matches(@"^[A-Z0-9\-_]+$").WithMessage("Code must contain only uppercase letters, numbers, hyphens, or underscores.");
    }
}
