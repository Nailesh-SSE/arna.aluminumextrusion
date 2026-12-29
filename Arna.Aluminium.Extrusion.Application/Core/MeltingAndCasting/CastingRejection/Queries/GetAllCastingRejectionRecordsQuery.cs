using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Queries;

public record GetAllCastingRejectionRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<CastingRejectionRecordDto>>;

public sealed class GetAllCastingRejectionRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllCastingRejectionRecordsQuery, List<CastingRejectionRecordDto>>
{
    public async Task<List<CastingRejectionRecordDto>> Handle(GetAllCastingRejectionRecordsQuery request, CancellationToken ct)
    {
        var query = context.CastingRejection.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new CastingRejectionRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                CastingBatchId = e.CastingBatchId,
                ReasonCodeId = e.ReasonCodeId,
                RejectionWeight = e.RejectionWeight,
                RejectionDate = e.RejectionDate,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}