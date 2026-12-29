using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Queries;

public record GetAllNonConformanceRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<NonConformanceRecordDto>>;

public sealed class GetAllNonConformanceRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllNonConformanceRecordsQuery, List<NonConformanceRecordDto>>
{
    public async Task<List<NonConformanceRecordDto>> Handle(GetAllNonConformanceRecordsQuery request, CancellationToken ct)
    {
        var query = context.NonConformance.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new NonConformanceRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                NCRNo = e.NCRNo,
                RawMaterialLotId = e.RawMaterialLotId,
                ProductionBatchId = e.ProductionBatchId,
                QualityCheckId = e.QualityCheckId,
                ProcessId = e.ProcessId,
                ReasonCodeId = e.ReasonCodeId,
                Severity = e.Severity,
                Disposition = e.Disposition,
                StatusId = e.StatusId,
                RaisedByUserId = e.RaisedByUserId,
                WIPBatchId = e.WIPBatchId,
                AffectedQuantity = e.AffectedQuantity,
                UomId = e.UomId,
                AffectedWeight = e.AffectedWeight,
                ProductionRejectionId = e.ProductionRejectionId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}