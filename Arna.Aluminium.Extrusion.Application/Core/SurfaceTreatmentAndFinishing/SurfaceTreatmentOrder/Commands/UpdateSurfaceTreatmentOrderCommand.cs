using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;

public record UpdateSurfaceTreatmentOrderCommand(SurfaceTreatmentOrderRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateSurfaceTreatmentOrderCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateSurfaceTreatmentOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateSurfaceTreatmentOrderCommand request, CancellationToken ct)
    {
        var entity = await context.SurfaceTreatmentOrder
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("SurfaceTreatmentOrder record not found in your scope.");

        entity.OrderNo = request.Dto.OrderNo;
        entity.SalesOrderId = request.Dto.SalesOrderId;
        entity.FinishMasterId = request.Dto.FinishMasterId;
        entity.TreatmentMasterId = request.Dto.TreatmentMasterId;
        entity.VendorSupplierId = request.Dto.VendorSupplierId;
        entity.StatusId = request.Dto.StatusId;
        entity.ProductionOperationId = request.Dto.ProductionOperationId;
        entity.RequiredDate = request.Dto.RequiredDate;
        entity.OperatorUserId = request.Dto.OperatorUserId;
        entity.IsOutsourced = request.Dto.IsOutsourced;
        entity.RequestKey = request.Dto.RequestKey;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceTreatmentOrder updated successfully.");
    }
}