using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;

public class SaveProductionQualityCheckCommandValidator : AbstractValidator<SaveProductionQualityCheckCommand>
{
    private static readonly string[] AllowedSubjects = ["WIP", "AGEING", "FINISH", "REWORK", "DIE"];

    public SaveProductionQualityCheckCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("Production quality check payload is required.");
        RuleFor(x => x.Dto.SubjectType)
            .NotEmpty().WithMessage("SubjectType is required.")
            .Must(s => AllowedSubjects.Contains((s ?? string.Empty).Trim().ToUpperInvariant()))
            .WithMessage("SubjectType must be one of: WIP, AGEING, FINISH, REWORK, DIE.");
        RuleFor(x => x.Dto.InspectedQuantity)
            .GreaterThan(0).When(x => x.Dto.InspectedQuantity.HasValue)
            .WithMessage("Inspected quantity must be greater than zero.");
        RuleFor(x => x.Dto.InspectedWeight)
            .GreaterThanOrEqualTo(0).When(x => x.Dto.InspectedWeight.HasValue)
            .WithMessage("Inspected weight cannot be negative.");
    }
}
