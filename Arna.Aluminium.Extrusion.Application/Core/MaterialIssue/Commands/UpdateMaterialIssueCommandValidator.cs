using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public class UpdateMaterialIssueCommandValidator : AbstractValidator<UpdateMaterialIssueCommand>
{
    public UpdateMaterialIssueCommandValidator()
    {
        RuleFor(x => x.Dto.Id)
            .GreaterThan(0).WithMessage("Material Issue Id is required.");

        RuleFor(x => x.Dto.BranchId)
            .GreaterThan(0).WithMessage("Branch is required.");

        RuleFor(x => x.Dto.PlantId)
            .GreaterThan(0).WithMessage("Plant is required.");

        RuleFor(x => x.Dto.StatusId)
            .GreaterThan(0).WithMessage("Status is required.");

        RuleFor(x => x.Dto.MaterialRequestId)
            .NotNull().WithMessage("Material Request Indent is required.")
            .GreaterThan(0).WithMessage("Material Request Indent is required.");
    }
}

