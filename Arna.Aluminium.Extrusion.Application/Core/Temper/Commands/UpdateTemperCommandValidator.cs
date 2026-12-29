using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Temper.Commands;

public class UpdateTemperCommandValidator : AbstractValidator<UpdateTemperCommand>
{
    public UpdateTemperCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Temper ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.TemperCode)
            .NotEmpty().WithMessage("Temper Code is required.")
            .MaximumLength(30).WithMessage("Temper Code must not exceed 30 characters.");

        RuleFor(x => x.Dto.TemperName)
            .NotEmpty().WithMessage("Temper Name is required.")
            .MaximumLength(100).WithMessage("Temper Name must not exceed 100 characters.");

        RuleFor(x => x.Dto.TemperType)
            .MaximumLength(50).WithMessage("Temper Type must not exceed 50 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
