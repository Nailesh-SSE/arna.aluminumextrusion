using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;

public class DeleteCustomerDeliveryAddressCommandValidator : AbstractValidator<DeleteCustomerDeliveryAddressCommand>
{
    public DeleteCustomerDeliveryAddressCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
