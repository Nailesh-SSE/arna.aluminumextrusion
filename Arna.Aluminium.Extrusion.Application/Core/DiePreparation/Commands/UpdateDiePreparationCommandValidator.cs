using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;

public class UpdateDiePreparationCommandValidator : AbstractValidator<UpdateDiePreparationCommand>
{
    public UpdateDiePreparationCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Die Preparation ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.DieId)
            .GreaterThan(0).WithMessage("Die is required.");

        RuleFor(x => x.Dto.PreparationNo)
            .NotEmpty().WithMessage("Preparation Number is required.")
            .MaximumLength(50).WithMessage("Preparation Number cannot exceed 50 characters.")
            .Matches(@"^[a-zA-Z0-9\-_/]+$").WithMessage("Preparation Number contains invalid characters.");

        RuleFor(x => x.Dto.PreparedByUserId)
            .GreaterThan(0).WithMessage("Responsible Technician/Engineer is required.");

        RuleFor(x => x.Dto.WorkDescription)
            .NotEmpty().WithMessage("Work Description is required.")
            .MinimumLength(5).WithMessage("Work Description must be at least 5 characters.")
            .MaximumLength(2000).WithMessage("Work Description cannot exceed 2000 characters.");

        RuleFor(x => x.Dto.PreparationType)
            .NotEmpty().WithMessage("Preparation Type is required.")
            .Must(x => x == "NEW_MANUFACTURE" || x == "REPAIR" || x == "CLEANING" || x == "MODIFICATION" || x == "REMAKE")
            .WithMessage("Preparation Type must be NEW_MANUFACTURE, REPAIR, CLEANING, MODIFICATION, or REMAKE.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.ProofReference)
            .MaximumLength(500).WithMessage("Proof Reference cannot exceed 500 characters.");
    }
}
