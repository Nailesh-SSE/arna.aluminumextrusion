using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;

public class SeedDefaultUomsCommandValidator : AbstractValidator<SeedDefaultUomsCommand>
{
    public SeedDefaultUomsCommandValidator()
    {
        RuleFor(x => x.BranchId)
            .GreaterThan(0).WithMessage("Valid Branch ID is required.");
    }
}
