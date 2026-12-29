using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Commands;

public class UpdateCastingChemicalCompositionCommandValidator : AbstractValidator<UpdateCastingChemicalCompositionCommand>
{
    public UpdateCastingChemicalCompositionCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("CastingChemicalComposition payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid CastingChemicalComposition Id is required.");
            RuleFor(x => x.Dto.CastingBatchId).GreaterThan(0).WithMessage("Valid CastingBatchId is required.");
            RuleFor(x => x.Dto.SampleNo).NotEmpty().WithMessage("SampleNo is required.");
            RuleFor(x => x.Dto.ChemicalKey).NotEmpty().WithMessage("ChemicalKey is required.");
            RuleFor(x => x.Dto.UomId).GreaterThan(0).WithMessage("Valid UomId is required.");
            RuleFor(x => x.Dto.TestedByUserId).GreaterThan(0).WithMessage("Valid TestedByUserId is required.");
        });
    }
}
