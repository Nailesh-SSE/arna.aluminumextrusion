using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Commands;

public class DeletePlantCommandValidator : AbstractValidator<DeletePlantCommand>
{
    public DeletePlantCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Plant Id is required.");
    }
}
