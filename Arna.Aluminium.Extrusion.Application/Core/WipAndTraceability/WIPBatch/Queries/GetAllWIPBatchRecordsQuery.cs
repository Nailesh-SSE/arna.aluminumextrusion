using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Queries;

public record GetAllWIPBatchRecordsQuery(
    int BranchId = 0,
    int PlantId = 0,
    int CompanyId = 0,
    int BeforeId = int.MaxValue,
    int PageSize = 50) : IRequest<List<WIPBatchRecordDto>>;

public sealed class GetAllWIPBatchRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllWIPBatchRecordsQuery, List<WIPBatchRecordDto>>
{
    public async Task<List<WIPBatchRecordDto>> Handle(GetAllWIPBatchRecordsQuery request, CancellationToken ct)
    {
        var take = Math.Clamp(request.PageSize, 1, 500);
        var query = context.WIPBatch.AsNoTracking()
            .Where(e => !e.IsDelete && e.Id < request.BeforeId);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new WIPBatchRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ProductionBatchId = e.ProductionBatchId,
                ProcessId = e.ProcessId,
                WarehouseLocationId = e.WarehouseLocationId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                BarcodeId = e.BarcodeId,
                StatusId = e.StatusId,
                WIPBatchNo = e.WIPBatchNo,
                ProductionOutputId = e.ProductionOutputId,
                ProductionOperationId = e.ProductionOperationId,
                ReceivedDateTime = e.ReceivedDateTime,
                ClosedDateTime = e.ClosedDateTime,
                RowVersion = e.RowVersion,
                IsActive = e.IsActive
            }).Take(take).ToListAsync(ct);
    }
}
