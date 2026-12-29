using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;

public class UpdateFormBusinessRulesCommandValidator : AbstractValidator<UpdateFormBusinessRulesCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateFormBusinessRulesCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Valid Rule Id is required.");

        RuleFor(x => x.Dto.FormId)
            .GreaterThan(0).WithMessage("Form Id is required.");

        RuleFor(x => x.Dto.Rules)
            .NotEmpty().WithMessage("Rules title/description is required.")
            .MaximumLength(250).WithMessage("Rules description cannot exceed 250 characters.");

        RuleFor(x => x.Dto.RulesCode)
            .NotEmpty().WithMessage("Rules Code is required.")
            .MaximumLength(100).WithMessage("Rules Code cannot exceed 100 characters.");

        RuleFor(x => x.Dto)
            .MustAsync(async (dto, ct) =>
            {
                if (dto == null || dto.FormId <= 0) return true;
                var rulesUpper = (dto.Rules ?? string.Empty).Trim().ToUpper();
                var rulesCodeUpper = (dto.RulesCode ?? string.Empty).Trim().ToUpper();

                var isDuplicate = await _context.FormBusinessRules
                    .AnyAsync(f => f.Id != dto.Id
                                && f.FormId == dto.FormId
                                && (f.RulesCode.ToUpper() == rulesCodeUpper || f.Rules.ToUpper() == rulesUpper)
                                && f.IsActive, ct);

                return !isDuplicate;
            }).WithMessage("A business rule with this Code or Name already exists for the selected form.");
    }
}
