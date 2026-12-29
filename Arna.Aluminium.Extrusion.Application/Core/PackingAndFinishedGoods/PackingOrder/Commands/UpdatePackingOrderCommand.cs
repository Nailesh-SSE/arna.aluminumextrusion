using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrder.Commands;

public record UpdatePackingOrderCommand(PackingOrderRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdatePackingOrderCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePackingOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdatePackingOrderCommand request, CancellationToken ct)
    {
        var entity = await context.PackingOrder
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("PackingOrder record not found in your scope.");

        entity.PackingOrderNo = request.Dto.PackingOrderNo;
        entity.SalesOrderId = request.Dto.SalesOrderId;
        entity.ProductionOrderId = request.Dto.ProductionOrderId;
        entity.StatusId = request.Dto.StatusId;
        entity.PlannedDate = request.Dto.PlannedDate;
        entity.RequestKey = request.Dto.RequestKey;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingOrder updated successfully.");
    }
}