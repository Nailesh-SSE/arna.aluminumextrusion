using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Commands;

public class UpdateNonConformanceCommandValidator : AbstractValidator<UpdateNonConformanceCommand>
{
    public UpdateNonConformanceCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("NonConformance payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid NonConformance Id is required.");
            RuleFor(x => x.Dto.NCRNo).NotEmpty().WithMessage("NCRNo is required.");
            RuleFor(x => x.Dto.ReasonCodeId).GreaterThan(0).WithMessage("Valid ReasonCodeId is required.");
            RuleFor(x => x.Dto.Severity).NotEmpty().WithMessage("Severity is required.");
            RuleFor(x => x.Dto.StatusId).GreaterThan(0).WithMessage("Valid StatusId is required.");
            RuleFor(x => x.Dto.RaisedByUserId).GreaterThan(0).WithMessage("Valid RaisedByUserId is required.");
        });
    }
}
