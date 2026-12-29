using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public class ReleaseProductionOrderCommandValidator : AbstractValidator<ReleaseProductionOrderCommand>
{
    public ReleaseProductionOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
