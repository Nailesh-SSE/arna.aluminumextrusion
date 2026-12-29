using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Queries;

public record GetReworkOrderByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<ReworkOrderRecordDto>>;

public sealed class GetReworkOrderByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetReworkOrderByIdQuery, Result<ReworkOrderRecordDto>>
{
    public async Task<Result<ReworkOrderRecordDto>> Handle(GetReworkOrderByIdQuery request, CancellationToken ct)
    {
        var query = context.ReworkOrder.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<ReworkOrderRecordDto>.Success(dto)
            : Result<ReworkOrderRecordDto>.Failure("ReworkOrder record not found.");
    }
}