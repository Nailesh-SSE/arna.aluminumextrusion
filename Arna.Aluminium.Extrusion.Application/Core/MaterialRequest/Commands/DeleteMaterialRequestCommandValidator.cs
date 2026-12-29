using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class DeleteMaterialRequestCommandValidator : AbstractValidator<DeleteMaterialRequestCommand>
{
    public DeleteMaterialRequestCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
