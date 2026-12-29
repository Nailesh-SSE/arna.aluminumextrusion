using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Queries;

public record GetScrapRecoveryByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<ScrapRecoveryRecordDto>>;

public sealed class GetScrapRecoveryByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetScrapRecoveryByIdQuery, Result<ScrapRecoveryRecordDto>>
{
    public async Task<Result<ScrapRecoveryRecordDto>> Handle(GetScrapRecoveryByIdQuery request, CancellationToken ct)
    {
        var query = context.ScrapRecovery.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new ScrapRecoveryRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ProductionRejectionId = e.ProductionRejectionId,
                DestinationItemId = e.DestinationItemId,
                RecoveryNo = e.RecoveryNo,
                WIPBatchId = e.WIPBatchId,
                RecoveryQuantity = e.RecoveryQuantity,
                UomId = e.UomId,
                RecoveryWeight = e.RecoveryWeight,
                WarehouseLocationId = e.WarehouseLocationId,
                RecoveryDateTime = e.RecoveryDateTime,
                RecoveredByUserId = e.RecoveredByUserId,
                StatusId = e.StatusId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<ScrapRecoveryRecordDto>.Success(dto)
            : Result<ScrapRecoveryRecordDto>.Failure("ScrapRecovery record not found.");
    }
}