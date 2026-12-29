using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Category.Commands;

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Invalid Category ID.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.CategoryCode)
            .NotEmpty().WithMessage("Category Code is required.")
            .MaximumLength(30).WithMessage("Category Code must not exceed 30 characters.");

        RuleFor(x => x.Dto.CategoryName)
            .NotEmpty().WithMessage("Category Name is required.")
            .MaximumLength(100).WithMessage("Category Name must not exceed 100 characters.");

        RuleFor(x => x.Dto.CategoryImage)
            .MaximumLength(500).WithMessage("Category Image path must not exceed 500 characters.");
    }
}
