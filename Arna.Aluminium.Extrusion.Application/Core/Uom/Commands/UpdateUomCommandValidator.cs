using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;

public class UpdateUomCommandValidator : AbstractValidator<UpdateUomCommand>
{
    public UpdateUomCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid UOM ID is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.UomCode)
            .NotEmpty().WithMessage("UOM Code is required.")
            .MaximumLength(20).WithMessage("UOM Code cannot exceed 20 characters.");

        RuleFor(x => x.Dto.UomName)
            .NotEmpty().WithMessage("UOM Name is required.")
            .MaximumLength(50).WithMessage("UOM Name cannot exceed 50 characters.");

        RuleFor(x => x.Dto.UomCategory)
            .NotEmpty().WithMessage("UOM Category is required.")
            .MaximumLength(30).WithMessage("UOM Category cannot exceed 30 characters.");

        RuleFor(x => x.Dto.ConversionFactorToBase)
            .GreaterThan(0).WithMessage("Conversion Factor To Base must be greater than 0.");
    }
}
