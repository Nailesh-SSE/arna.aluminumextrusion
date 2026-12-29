using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class ApproveMaterialRequestCommandValidator : AbstractValidator<ApproveMaterialRequestCommand>
{
    public ApproveMaterialRequestCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
