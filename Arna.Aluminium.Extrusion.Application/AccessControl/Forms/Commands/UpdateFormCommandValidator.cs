using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;

public class UpdateFormCommandValidator : AbstractValidator<UpdateFormCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateFormCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Form Id is required.");

        RuleFor(x => x.Dto.FormName)
            .NotEmpty().WithMessage("Form Name is required.")
            .MaximumLength(100).WithMessage("Form Name cannot exceed 100 characters.")
            .MustAsync(async (cmd, name, ct) =>
            {
                if (string.IsNullOrWhiteSpace(name) || cmd.Dto == null) return true;
                var trimmed = name.Trim().ToLower();
                var exists = await _context.Forms
                    .AnyAsync(f => f.Id != cmd.Dto.Id && f.FormName.ToLower() == trimmed && !f.IsDelete, ct);
                return !exists;
            }).WithMessage("A form with this name already exists.");

        RuleFor(x => x.Dto.FormUrl)
            .NotEmpty().WithMessage("Form URL is required.")
            .MaximumLength(200).WithMessage("Form URL cannot exceed 200 characters.")
            .MustAsync(async (cmd, url, ct) =>
            {
                if (string.IsNullOrWhiteSpace(url) || url.Trim() == "#" || cmd.Dto == null) return true;
                var trimmed = url.Trim().ToLower();
                var exists = await _context.Forms
                    .AnyAsync(f => f.Id != cmd.Dto.Id && f.FormUrl.ToLower() == trimmed && !f.IsDelete, ct);
                return !exists;
            }).WithMessage("A form with this URL already exists.");

        RuleFor(x => x.Dto.MenuIconClass)
            .NotEmpty().WithMessage("Menu Icon Class is required.")
            .MaximumLength(100).WithMessage("Menu Icon Class cannot exceed 100 characters.");

        RuleFor(x => x.Dto.DisplayIndex)
            .GreaterThanOrEqualTo(0).WithMessage("Display Index must be 0 or greater.");
    }
}
