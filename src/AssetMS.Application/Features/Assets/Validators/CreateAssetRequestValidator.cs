using AssetMS.Application.Features.Assets.DTOs;
using FluentValidation;

namespace AssetMS.Application.Features.Assets.Validators;

public class CreateAssetRequestValidator : AbstractValidator<CreateAssetRequest>
{
    public CreateAssetRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Asset name is required.")
            .MaximumLength(300).WithMessage("Asset name must not exceed 300 characters.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category is required.");

        RuleFor(x => x.OrganizationUnitId)
            .NotEmpty().WithMessage("Organizational unit is required.");

        RuleFor(x => x.SerialNumber)
            .MaximumLength(200).When(x => x.SerialNumber != null);

        RuleFor(x => x.Manufacturer)
            .MaximumLength(200).When(x => x.Manufacturer != null);

        RuleFor(x => x.Model)
            .MaximumLength(200).When(x => x.Model != null);

        RuleFor(x => x.PurchaseCost)
            .GreaterThanOrEqualTo(0).When(x => x.PurchaseCost.HasValue)
            .WithMessage("Purchase cost must be a non-negative value.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid asset status value.");
    }
}

public class UpdateAssetRequestValidator : AbstractValidator<UpdateAssetRequest>
{
    public UpdateAssetRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Asset name is required.")
            .MaximumLength(300);

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category is required.");

        RuleFor(x => x.SerialNumber)
            .MaximumLength(200).When(x => x.SerialNumber != null);

        RuleFor(x => x.PurchaseCost)
            .GreaterThanOrEqualTo(0).When(x => x.PurchaseCost.HasValue);
    }
}
