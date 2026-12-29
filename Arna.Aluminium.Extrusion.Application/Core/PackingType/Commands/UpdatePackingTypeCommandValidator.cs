using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingType.Commands;

public class UpdatePackingTypeCommandValidator : AbstractValidator<UpdatePackingTypeCommand>
{
    public UpdatePackingTypeCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Packing Type ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PackingTypeCode)
            .NotEmpty().WithMessage("Packing Type Code is required.")
            .MaximumLength(30).WithMessage("Packing Type Code must not exceed 30 characters.");

        RuleFor(x => x.Dto.PackingTypeName)
            .NotEmpty().WithMessage("Packing Type Name is required.")
            .MaximumLength(100).WithMessage("Packing Type Name must not exceed 100 characters.");

        RuleFor(x => x.Dto.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
    }
}
