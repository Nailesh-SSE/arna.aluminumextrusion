using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;

public record UpdatePackingSpecificationCommand(PackingSpecificationRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdatePackingSpecificationCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePackingSpecificationCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdatePackingSpecificationCommand request, CancellationToken ct)
    {
        var entity = await context.PackingSpecification
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("PackingSpecification record not found in your scope.");

        entity.PackingSpecificationCode = request.Dto.PackingSpecificationCode;
        entity.PackingSpecificationName = request.Dto.PackingSpecificationName;
        entity.CustomerId = request.Dto.CustomerId;
        entity.ItemId = request.Dto.ItemId;
        entity.ProfileId = request.Dto.ProfileId;
        entity.PackingTypeId = request.Dto.PackingTypeId;
        entity.PackingBasis = request.Dto.PackingBasis;
        entity.BundleQuantity = request.Dto.BundleQuantity;
        entity.BundleQuantityUomId = request.Dto.BundleQuantityUomId;
        entity.LabelRequired = request.Dto.LabelRequired;
        entity.LabelInstruction = request.Dto.LabelInstruction;
        entity.SpecialInstruction = request.Dto.SpecialInstruction;
        entity.EffectiveFrom = request.Dto.EffectiveFrom;
        entity.EffectiveTo = request.Dto.EffectiveTo;
        entity.IsDefault = request.Dto.IsDefault;
        entity.StatusId = request.Dto.StatusId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingSpecification updated successfully.");
    }
}