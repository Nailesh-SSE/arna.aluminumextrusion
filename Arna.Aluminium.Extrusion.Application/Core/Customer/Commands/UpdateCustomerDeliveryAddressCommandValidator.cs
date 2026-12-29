using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;

public class UpdateCustomerDeliveryAddressCommandValidator : AbstractValidator<UpdateCustomerDeliveryAddressCommand>
{
    public UpdateCustomerDeliveryAddressCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid delivery address ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.CustomerId)
            .GreaterThan(0).WithMessage("Customer is required.");

        RuleFor(x => x.Dto.AddressType)
            .NotEmpty().WithMessage("Address Type is required.")
            .MaximumLength(50).WithMessage("Address Type must not exceed 50 characters.");

        RuleFor(x => x.Dto.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(500).WithMessage("Address must not exceed 500 characters.");

        RuleFor(x => x.Dto.Country)
            .NotEmpty().WithMessage("Country is required.")
            .MaximumLength(100).WithMessage("Country must not exceed 100 characters.");

        RuleFor(x => x.Dto.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City must not exceed 100 characters.");

        RuleFor(x => x.Dto.Pincode)
            .NotEmpty().WithMessage("Pincode is required.")
            .MaximumLength(20).WithMessage("Pincode must not exceed 20 characters.");

        RuleFor(x => x.Dto.StateId)
            .GreaterThan(0)
            .When(x => x.Dto.StateId.HasValue)
            .WithMessage("State must be valid.");
    }
}
