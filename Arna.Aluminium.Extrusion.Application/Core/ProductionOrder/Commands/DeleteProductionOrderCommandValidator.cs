using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public class DeleteProductionOrderCommandValidator : AbstractValidator<DeleteProductionOrderCommand>
{
    public DeleteProductionOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
