using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;

public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid customer ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.CustomerCode)
            .NotEmpty().WithMessage("Customer Code is required.")
            .MaximumLength(50).WithMessage("Customer Code must not exceed 50 characters.");

        RuleFor(x => x.Dto.BusinessName)
            .NotEmpty().WithMessage("Business Name is required.")
            .MaximumLength(200).WithMessage("Business Name must not exceed 200 characters.");

        RuleFor(x => x.Dto.ContactPersonName)
            .NotEmpty().WithMessage("Contact Person Name is required.")
            .MaximumLength(200).WithMessage("Contact Person Name must not exceed 200 characters.");

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage("Email Address is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

        RuleFor(x => x.Dto.PhoneNo)
            .NotEmpty().WithMessage("Phone Number is required.")
            .MaximumLength(50).WithMessage("Phone number must not exceed 50 characters.");

        RuleFor(x => x.Dto.GSTNo)
            .NotEmpty().WithMessage("GST Number is required.")
            .MaximumLength(50).WithMessage("GST number must not exceed 50 characters.");
    }
}
