using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Commands;

public class DeleteFinishMasterCommandValidator : AbstractValidator<DeleteFinishMasterCommand>
{
    public DeleteFinishMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
