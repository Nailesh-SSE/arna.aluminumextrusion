using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;

public class UpdateMeltingChemicalCompositionCommandValidator : AbstractValidator<UpdateMeltingChemicalCompositionCommand>
{
    public UpdateMeltingChemicalCompositionCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("MeltingChemicalComposition payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid MeltingChemicalComposition Id is required.");
            RuleFor(x => x.Dto.MeltingBatchId).GreaterThan(0).WithMessage("Valid MeltingBatchId is required.");
            RuleFor(x => x.Dto.SampleNo).NotEmpty().WithMessage("SampleNo is required.");
            RuleFor(x => x.Dto.ChemicalKey).NotEmpty().WithMessage("ChemicalKey is required.");
            RuleFor(x => x.Dto.TestedByUserId).GreaterThan(0).WithMessage("Valid TestedByUserId is required.");
        });
    }
}
