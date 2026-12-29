using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Commands;

public class UpdateProfileMasterCommandValidator : AbstractValidator<UpdateProfileMasterCommand>
{
    public UpdateProfileMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Profile ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.ItemId)
            .GreaterThan(0).WithMessage("Linked PROFILE Inventory Item is required.");

        RuleFor(x => x.Dto.ProfileCode)
            .NotEmpty().WithMessage("Profile Code is required.")
            .MaximumLength(50).WithMessage("Profile Code must not exceed 50 characters.");

        RuleFor(x => x.Dto.ProfileName)
            .NotEmpty().WithMessage("Profile Name is required.")
            .MaximumLength(150).WithMessage("Profile Name must not exceed 150 characters.");

        RuleFor(x => x.Dto.AlloyId)
            .GreaterThan(0).WithMessage("Alloy is required.");

        RuleFor(x => x.Dto.DrawingNumber)
            .MaximumLength(100).WithMessage("Drawing Number must not exceed 100 characters.");

        RuleFor(x => x.Dto.NominalWeightPerMeterKg)
            .GreaterThan(0m)
            .When(x => x.Dto.NominalWeightPerMeterKg.HasValue)
            .WithMessage("Nominal Weight per meter (kg/m) must be greater than zero.");

        RuleFor(x => x.Dto.StandardLengthMm)
            .GreaterThan(0m)
            .When(x => x.Dto.StandardLengthMm.HasValue)
            .WithMessage("Standard Length (mm) must be greater than zero.");

        RuleForEach(x => x.Dto.Dimensions).ChildRules(dim =>
        {
            dim.RuleFor(d => d.NominalValue)
                .GreaterThan(0m)
                .WithMessage("Dimension nominal value must be greater than zero.");

            dim.RuleFor(d => d.UomId)
                .GreaterThan(0)
                .WithMessage("Dimension UOM is required.");
        });
    }
}
