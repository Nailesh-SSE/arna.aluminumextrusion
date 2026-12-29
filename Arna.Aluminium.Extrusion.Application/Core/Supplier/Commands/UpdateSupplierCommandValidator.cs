using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;

public class UpdateSupplierCommandValidator : AbstractValidator<UpdateSupplierCommand>
{
    public UpdateSupplierCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Supplier Id is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.SupplierCode)
            .NotEmpty().WithMessage("Supplier code is required.")
            .MaximumLength(50).WithMessage("Supplier code cannot exceed 50 characters.");

        RuleFor(x => x.Dto.SupplierName)
            .NotEmpty().WithMessage("Supplier name is required.")
            .MaximumLength(200).WithMessage("Supplier name cannot exceed 200 characters.");

        RuleFor(x => x.Dto.ContactPerson)
            .NotEmpty().WithMessage("Contact person is required.")
            .MaximumLength(100).WithMessage("Contact person cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Phone)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^[+0-9\s\-()]{7,20}$").WithMessage("Invalid phone number format.")
            .MaximumLength(50).WithMessage("Phone cannot exceed 50 characters.");

        RuleFor(x => x.Dto.Address)
            .NotEmpty().WithMessage("Office & plant address is required.")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters.");

        RuleFor(x => x.Dto.GstNumber)
            .NotEmpty().WithMessage("GST number is required.")
            .Matches(@"^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}[0-9A-Za-z]{1}[Zz][0-9A-Za-z]{1}$")
            .WithMessage("Invalid GST number format (e.g. 24AAACV1234F1Z5).")
            .MaximumLength(50).WithMessage("GST number cannot exceed 50 characters.");

        RuleFor(x => x.Dto.PaymentTerms)
            .NotEmpty().WithMessage("Payment terms are required.")
            .MaximumLength(100).WithMessage("Payment terms cannot exceed 100 characters.");

        RuleFor(x => x.Dto.PanNumber)
            .Matches(@"^[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}$")
            .WithMessage("Invalid PAN format (e.g. AAACV1234F).")
            .When(x => !string.IsNullOrWhiteSpace(x.Dto.PanNumber));
    }
}

