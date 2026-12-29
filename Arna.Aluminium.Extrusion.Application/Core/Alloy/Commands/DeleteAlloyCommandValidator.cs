using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;

public class DeleteAlloyCommandValidator : AbstractValidator<DeleteAlloyCommand>
{
    public DeleteAlloyCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
