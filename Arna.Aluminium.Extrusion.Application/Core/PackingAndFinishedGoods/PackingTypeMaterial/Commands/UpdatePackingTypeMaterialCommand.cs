using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingTypeMaterial.Commands;

public record UpdatePackingTypeMaterialCommand(PackingTypeMaterialRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdatePackingTypeMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePackingTypeMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdatePackingTypeMaterialCommand request, CancellationToken ct)
    {
        var entity = await context.PackingTypeMaterial
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("PackingTypeMaterial record not found in your scope.");

        entity.PackingTypeId = request.Dto.PackingTypeId;
        entity.PackingMaterialId = request.Dto.PackingMaterialId;
        entity.SequenceNo = request.Dto.SequenceNo;
        entity.StandardQuantity = request.Dto.StandardQuantity;
        entity.UomId = request.Dto.UomId;
        entity.IsMandatory = request.Dto.IsMandatory;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingTypeMaterial updated successfully.");
    }
}