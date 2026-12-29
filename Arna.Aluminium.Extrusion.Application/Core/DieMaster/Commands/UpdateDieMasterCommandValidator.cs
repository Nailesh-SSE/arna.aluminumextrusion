using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;

public class UpdateDieMasterCommandValidator : AbstractValidator<UpdateDieMasterCommand>
{
    public UpdateDieMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Die ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.DieCode)
            .NotEmpty().WithMessage("Die Code is required.")
            .MaximumLength(50).WithMessage("Die Code must not exceed 50 characters.");

        RuleFor(x => x.Dto.DieName)
            .NotEmpty().WithMessage("Die Name is required.")
            .MaximumLength(150).WithMessage("Die Name must not exceed 150 characters.");

        RuleFor(x => x.Dto.ProfileId)
            .GreaterThan(0).WithMessage("Profile is required.");

        RuleFor(x => x.Dto.CavityCount)
            .InclusiveBetween(1, 32).WithMessage("Cavity Count must be between 1 and 32.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.DieType)
            .MaximumLength(50).WithMessage("Die Type must not exceed 50 characters.");

        RuleFor(x => x.Dto.LocationId)
            .GreaterThan(0)
            .When(x => x.Dto.LocationId.HasValue)
            .WithMessage("Storage location must be valid.");
    }
}
