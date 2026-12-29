using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Commands;

public class UpdateItemMasterCommandValidator : AbstractValidator<UpdateItemMasterCommand>
{
    public UpdateItemMasterCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Item ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.ItemCode)
            .NotEmpty().WithMessage("Item Code is required.")
            .MaximumLength(100).WithMessage("Item Code must not exceed 100 characters.");

        RuleFor(x => x.Dto.ItemName)
            .NotEmpty().WithMessage("Item Name is required.")
            .MaximumLength(255).WithMessage("Item Name must not exceed 255 characters.");

        RuleFor(x => x.Dto.UomId)
            .GreaterThan(0).WithMessage("Base UOM is required.");

        RuleFor(x => x.Dto.ItemType)
            .NotEmpty().WithMessage("Item Type is required.")
            .MaximumLength(30).WithMessage("Item Type must not exceed 30 characters.");
    }
}
