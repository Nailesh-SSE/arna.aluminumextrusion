using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;

public class DeleteWarehouseLocationCommandValidator : AbstractValidator<DeleteWarehouseLocationCommand>
{
    public DeleteWarehouseLocationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
