using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Queries;

public record GetAllReworkOrderRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<ReworkOrderRecordDto>>;

public sealed class GetAllReworkOrderRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllReworkOrderRecordsQuery, List<ReworkOrderRecordDto>>
{
    public async Task<List<ReworkOrderRecordDto>> Handle(GetAllReworkOrderRecordsQuery request, CancellationToken ct)
    {
        var query = context.ReworkOrder.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new ReworkOrderRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ReworkNo = e.ReworkNo,
                NonConformanceId = e.NonConformanceId,
                ProductionBatchId = e.ProductionBatchId,
                ReworkProcessId = e.ReworkProcessId,
                PlannedQuantity = e.PlannedQuantity,
                PlannedByUserId = e.PlannedByUserId,
                StatusId = e.StatusId,
                SourceWIPBatchId = e.SourceWIPBatchId,
                UomId = e.UomId,
                PlannedWeight = e.PlannedWeight,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}