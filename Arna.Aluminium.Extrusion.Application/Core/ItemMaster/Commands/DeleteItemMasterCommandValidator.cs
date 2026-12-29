using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Commands;

public class DeleteItemMasterCommandValidator : AbstractValidator<DeleteItemMasterCommand>
{
    public DeleteItemMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
