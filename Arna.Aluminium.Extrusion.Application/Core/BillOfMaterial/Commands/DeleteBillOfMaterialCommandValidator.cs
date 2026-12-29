using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Commands;

public class DeleteBillOfMaterialCommandValidator : AbstractValidator<DeleteBillOfMaterialCommand>
{
    public DeleteBillOfMaterialCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid entity identifier (Id) is required.");
    }
}
