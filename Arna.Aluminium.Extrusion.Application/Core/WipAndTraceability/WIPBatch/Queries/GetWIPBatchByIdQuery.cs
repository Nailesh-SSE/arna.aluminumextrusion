using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Queries;

public record GetWIPBatchByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<WIPBatchRecordDto>>;

public sealed class GetWIPBatchByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetWIPBatchByIdQuery, Result<WIPBatchRecordDto>>
{
    public async Task<Result<WIPBatchRecordDto>> Handle(GetWIPBatchByIdQuery request, CancellationToken ct)
    {
        var query = context.WIPBatch.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<WIPBatchRecordDto>.Success(dto)
            : Result<WIPBatchRecordDto>.Failure("WIPBatch record not found.");
    }
}