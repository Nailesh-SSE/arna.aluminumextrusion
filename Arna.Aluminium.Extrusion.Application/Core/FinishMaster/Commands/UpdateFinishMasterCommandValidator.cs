using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Commands;

public class UpdateFinishMasterCommandValidator : AbstractValidator<UpdateFinishMasterCommand>
{
    public UpdateFinishMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Finish ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.FinishCode)
            .NotEmpty().WithMessage("Finish Code is required.")
            .MaximumLength(30).WithMessage("Finish Code must not exceed 30 characters.");

        RuleFor(x => x.Dto.FinishName)
            .NotEmpty().WithMessage("Finish Name is required.")
            .MaximumLength(100).WithMessage("Finish Name must not exceed 100 characters.");

        RuleFor(x => x.Dto.FinishCategory)
            .NotEmpty().WithMessage("Finish Category is required.")
            .MaximumLength(50).WithMessage("Finish Category must not exceed 50 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
