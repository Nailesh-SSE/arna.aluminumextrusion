using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class CancelMaterialRequestCommandValidator : AbstractValidator<CancelMaterialRequestCommand>
{
    public CancelMaterialRequestCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
