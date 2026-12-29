using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;

public class DeleteConfigurationCommandValidator : AbstractValidator<DeleteConfigurationCommand>
{
    public DeleteConfigurationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Configuration Id is required.");
    }
}
