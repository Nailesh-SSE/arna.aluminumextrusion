using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;

public class UpdateConfigurationCommandValidator : AbstractValidator<UpdateConfigurationCommand>
{
    public UpdateConfigurationCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Configuration Id is required.");

        RuleFor(x => x.Dto.Configkey)
            .NotEmpty().WithMessage("Config Key is required.")
            .MaximumLength(100).WithMessage("Config Key cannot exceed 100 characters.");

        RuleFor(x => x.Dto.ConfigName)
            .NotEmpty().WithMessage("Config Name is required.")
            .MaximumLength(150).WithMessage("Config Name cannot exceed 150 characters.");

        RuleFor(x => x.Dto.ConfigValue)
            .NotEmpty().WithMessage("Config Value is required.");
    }
}
