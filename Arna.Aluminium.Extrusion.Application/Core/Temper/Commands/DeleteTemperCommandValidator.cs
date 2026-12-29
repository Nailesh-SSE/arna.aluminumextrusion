using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Temper.Commands;

public class DeleteTemperCommandValidator : AbstractValidator<DeleteTemperCommand>
{
    public DeleteTemperCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
