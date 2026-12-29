using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateUserCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().WithMessage("First Name is required.")
            .MaximumLength(50).WithMessage("First Name cannot exceed 50 characters.");

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().WithMessage("Last Name is required.")
            .MaximumLength(50).WithMessage("Last Name cannot exceed 50 characters.");

        RuleFor(x => x.Dto.UserName)
            .NotEmpty().WithMessage("User Name is required.")
            .MaximumLength(50).WithMessage("User Name cannot exceed 50 characters.")
            .MustAsync(async (userName, ct) =>
            {
                if (string.IsNullOrWhiteSpace(userName)) return true;
                var trimmed = userName.Trim().ToLower();
                var exists = await _context.Users.AnyAsync(u => u.UserName.ToLower() == trimmed && !u.IsDelete, ct);
                return !exists;
            }).WithMessage("A user with this username already exists.");

        RuleFor(x => x.Dto.EmailId)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");

        RuleFor(x => x.Dto.BranchId)
            .Must(c => c.HasValue && c.Value > 0)
            .When(x => !x.Dto.IsGlobal)
            .WithMessage("A valid Branch is required for branch-specific users.");

        RuleFor(x => x.Dto.ContactNo)
            .Matches(@"^(0|\+91[\-\s]?)?[6-9]\d{9}$")
            .When(x => !string.IsNullOrWhiteSpace(x.Dto.ContactNo))
            .WithMessage("Invalid contact number format. Please enter a valid 10-digit mobile number.")
            .MaximumLength(20).WithMessage("Contact Number cannot exceed 20 characters.");
    }
}
