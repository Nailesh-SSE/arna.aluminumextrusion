using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Commands;

public class DeleteSalesOrderCommandValidator : AbstractValidator<DeleteSalesOrderCommand>
{
    public DeleteSalesOrderCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
