using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;

public class DeleteProcessMasterCommandValidator : AbstractValidator<DeleteProcessMasterCommand>
{
    public DeleteProcessMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
