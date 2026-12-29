using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;

public class DeleteMeltingChemicalCompositionCommandValidator : AbstractValidator<DeleteMeltingChemicalCompositionCommand>
{
    public DeleteMeltingChemicalCompositionCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Valid MeltingChemicalComposition Id is required.");
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
    }
}