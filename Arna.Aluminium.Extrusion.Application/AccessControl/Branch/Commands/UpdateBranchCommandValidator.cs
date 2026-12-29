using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;

public class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateBranchCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Branch Id is required.")
            .MustAsync(async (id, ct) =>
            {
                return await _context.Branch.AnyAsync(c => c.Id == id && !c.IsDelete, ct);
            }).WithMessage("The selected branch does not exist or has been deleted.");

        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Branch Name is required.")
            .MaximumLength(150).WithMessage("Branch Name cannot exceed 150 characters.")
            .MustAsync(async (cmd, name, ct) =>
            {
                if (string.IsNullOrWhiteSpace(name) || cmd.Dto == null) return true;
                var trimmed = name.Trim().ToLower();
                var exists = await _context.Branch
                    .AnyAsync(c => c.Id != cmd.Dto.Id && c.Name.ToLower() == trimmed && !c.IsDelete, ct);
                return !exists;
            }).WithMessage("A branch with this name already exists.");

        RuleFor(x => x.Dto.Email)
            .EmailAddress().WithMessage("Invalid email format.")
            .When(x => !string.IsNullOrWhiteSpace(x.Dto.Email))
            .MustAsync(async (cmd, email, ct) =>
            {
                if (string.IsNullOrWhiteSpace(email) || cmd.Dto == null) return true;
                var trimmed = email.Trim().ToLower();
                var exists = await _context.Branch
                    .AnyAsync(c => c.Id != cmd.Dto.Id && c.Email.ToLower() == trimmed && !c.IsDelete, ct);
                return !exists;
            }).WithMessage("A branch with this email already exists.")
            .When(x => !string.IsNullOrWhiteSpace(x.Dto.Email));

        RuleFor(x => x.Dto.PhoneNo)
            .NotEmpty().WithMessage("Phone Number is required.")
            .Matches(@"^[+0-9\s\-()]{7,20}$").WithMessage("Invalid phone number format.");

        RuleFor(x => x.Dto.Address1)
            .NotEmpty().WithMessage("Address Line 1 is required.");

        RuleFor(x => x.Dto.StateId)
            .NotNull().WithMessage("State is required.")
            .GreaterThan(0).WithMessage("Please select a valid State.");

        RuleFor(x => x.Dto.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Pincode)
            .NotEmpty().WithMessage("Pincode is required.")
            .Matches(@"^\d{6}$").WithMessage("Pincode must be a 6-digit number.");

        RuleFor(x => x.Dto.GSTNo)
            .NotEmpty().WithMessage("GST Number is required.")
            .Matches(@"^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}[0-9A-Za-z]{1}[Zz][0-9A-Za-z]{1}$")
            .WithMessage("Invalid GST Number format (e.g. 24ABCDE1234F1Z5).")
            .MustAsync(async (cmd, gst, ct) =>
            {
                if (string.IsNullOrWhiteSpace(gst) || cmd.Dto == null) return true;
                var trimmed = gst.Trim().ToLower();
                var exists = await _context.Branch
                    .AnyAsync(c => c.Id != cmd.Dto.Id && c.GSTNo.ToLower() == trimmed && !c.IsDelete, ct);
                return !exists;
            }).WithMessage("A branch with this GST number already exists.");
    }
}
