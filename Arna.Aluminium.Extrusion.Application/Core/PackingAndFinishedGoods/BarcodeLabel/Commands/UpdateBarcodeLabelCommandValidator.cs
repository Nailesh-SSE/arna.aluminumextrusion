using FluentValidation;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Commands;

public class UpdateBarcodeLabelCommandValidator : AbstractValidator<UpdateBarcodeLabelCommand>
{
    public UpdateBarcodeLabelCommandValidator()
    {
        RuleFor(x => x.BranchId).GreaterThan(0).WithMessage("Branch is required.");
        RuleFor(x => x.PlantId).GreaterThan(0).WithMessage("Plant is required.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User is required.");
        RuleFor(x => x.Dto).NotNull().WithMessage("BarcodeLabel payload is required.");
        When(x => x.Dto != null, () =>
        {
            RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Valid BarcodeLabel Id is required.");
            RuleFor(x => x.Dto.BarcodeType).NotEmpty().WithMessage("BarcodeType is required.");
            RuleFor(x => x.Dto.BarcodeValue).NotEmpty().WithMessage("BarcodeValue is required.");
            RuleFor(x => x.Dto.EntityType).NotEmpty().WithMessage("EntityType is required.");
            RuleFor(x => x.Dto.EntityId).GreaterThan(0).WithMessage("Valid EntityId is required.");
            RuleFor(x => x.Dto.LabelType).NotEmpty().WithMessage("LabelType is required.");
            RuleFor(x => x.Dto.PrintStatus).NotEmpty().WithMessage("PrintStatus is required.");
        });
    }
}
