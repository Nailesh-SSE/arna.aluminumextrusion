using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Commands;

public record CreateSurfaceTreatmentOrderCommand(CreateSurfaceTreatmentOrderDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateSurfaceTreatmentOrderCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateSurfaceTreatmentOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSurfaceTreatmentOrderCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.Items.Count == 0) return Result<int>.Failure("At least one item is required for a surface treatment order.");
        if (dto.IsOutsourced && !dto.VendorSupplierId.HasValue) return Result<int>.Failure("VendorSupplierId is required for outsourced surface treatment.");

        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        if (dto.RequestKey != Guid.Empty)
        {
            var existing = await context.SurfaceTreatmentOrder.AsNoTracking()
                .FirstOrDefaultAsync(o => o.RequestKey == dto.RequestKey && o.BranchId == request.BranchId && !o.IsDelete, ct);
            if (existing != null) return Result<int>.Success(existing.Id, "Surface treatment order already created (idempotent).");
        }

        var openStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.SurfaceTreatment, StatusConstants.Codes.Open, ct);
        var order = new Domain.Entities.Core.SurfaceTreatmentOrder
        {
            CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
            OrderNo = DownstreamScopeHelper.GenerateDocNo("STF", request.PlantId), SalesOrderId = dto.SalesOrderId,
            FinishMasterId = dto.FinishMasterId, TreatmentMasterId = dto.TreatmentMasterId, VendorSupplierId = dto.VendorSupplierId,
            ProductionOperationId = dto.ProductionOperationId, IsOutsourced = dto.IsOutsourced, RequiredDate = dto.RequiredDate,
            OperatorUserId = request.UserId, StatusId = openStatus,
            RequestKey = dto.RequestKey == Guid.Empty ? Guid.NewGuid() : dto.RequestKey,
            IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.SurfaceTreatmentOrder.Add(order);
        await context.SaveChangesAsync(ct);

        foreach (var item in dto.Items)
        {
            var wip = await context.WIPBatch.AsNoTracking().FirstOrDefaultAsync(w => w.Id == item.SourceWIPBatchId && w.BranchId == request.BranchId && !w.IsDelete, ct);
            if (wip == null) return Result<int>.Failure($"WIPBatch #{item.SourceWIPBatchId} not found.");
            context.SurfaceTreatmentItem.Add(new Domain.Entities.Core.SurfaceTreatmentItem
            {
                CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                SurfaceTreatmentOrderId = order.Id, ProductionBatchId = wip.ProductionBatchId, SourceWIPBatchId = wip.Id,
                InputQuantity = item.InputQuantity, InputWeight = item.InputWeight, RequiredColourCode = item.RequiredColourCode, UomId = wip.UomId,
                IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            });
        }
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(order.Id, $"Surface treatment order {order.OrderNo} created.");
    }
}
