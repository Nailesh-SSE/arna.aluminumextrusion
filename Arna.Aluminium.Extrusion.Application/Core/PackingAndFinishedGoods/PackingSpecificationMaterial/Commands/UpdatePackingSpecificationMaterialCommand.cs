using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Commands;

public record UpdatePackingSpecificationMaterialCommand(PackingSpecificationMaterialRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdatePackingSpecificationMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePackingSpecificationMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdatePackingSpecificationMaterialCommand request, CancellationToken ct)
    {
        var entity = await context.PackingSpecificationMaterial
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("PackingSpecificationMaterial record not found in your scope.");

        entity.PackingSpecificationId = request.Dto.PackingSpecificationId;
        entity.PackingMaterialId = request.Dto.PackingMaterialId;
        entity.SequenceNo = request.Dto.SequenceNo;
        entity.QuantityPerBundle = request.Dto.QuantityPerBundle;
        entity.UomId = request.Dto.UomId;
        entity.IsMandatory = request.Dto.IsMandatory;
        entity.MaterialInstruction = request.Dto.MaterialInstruction;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingSpecificationMaterial updated successfully.");
    }
}