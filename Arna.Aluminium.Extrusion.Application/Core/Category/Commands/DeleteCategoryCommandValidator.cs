using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.Category.Commands;

public class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
