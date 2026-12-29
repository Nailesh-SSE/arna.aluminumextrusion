using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;

public class DeleteTreatmentMasterCommandValidator : AbstractValidator<DeleteTreatmentMasterCommand>
{
    public DeleteTreatmentMasterCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
