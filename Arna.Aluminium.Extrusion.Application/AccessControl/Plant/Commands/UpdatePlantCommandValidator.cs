using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Commands;

public class UpdatePlantCommandValidator : AbstractValidator<UpdatePlantCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdatePlantCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Plant Id is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantCode)
            .NotEmpty().WithMessage("Plant Code is required.")
            .MaximumLength(50).WithMessage("Plant Code cannot exceed 50 characters.")
            .MustAsync(async (cmd, code, ct) =>
            {
                if (string.IsNullOrWhiteSpace(code) || cmd.Dto == null) return true;
                var trimmed = code.Trim().ToLower();
                var exists = await _context.Plant
                    .AnyAsync(p => p.Id != cmd.Dto.Id && p.BranchId == cmd.Dto.BranchId && p.PlantCode.ToLower() == trimmed && !p.IsDelete, ct);
                return !exists;
            }).WithMessage("A Plant with this code already exists for the branch.");

        RuleFor(x => x.Dto.PlantName)
            .NotEmpty().WithMessage("Plant Name is required.")
            .MaximumLength(150).WithMessage("Plant Name cannot exceed 150 characters.");

        RuleFor(x => x.Dto.Address1)
            .NotEmpty().WithMessage("Plant Address is required.")
            .MaximumLength(250).WithMessage("Plant Address cannot exceed 250 characters.");

        RuleFor(x => x.Dto.StateId)
            .NotNull().WithMessage("State is required.")
            .GreaterThan(0).WithMessage("Please select a valid State.");

        RuleFor(x => x.Dto.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

        RuleFor(x => x.Dto.Pincode)
            .NotEmpty().WithMessage("Pincode is required.")
            .Matches(@"^\d{6}$").WithMessage("Pincode must be a 6-digit number.");
    }
}
