using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Queries;

public record GetAllMeltingObservationRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<MeltingObservationRecordDto>>;

public sealed class GetAllMeltingObservationRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllMeltingObservationRecordsQuery, List<MeltingObservationRecordDto>>
{
    public async Task<List<MeltingObservationRecordDto>> Handle(GetAllMeltingObservationRecordsQuery request, CancellationToken ct)
    {
        var query = context.MeltingObservation.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new MeltingObservationRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                MeltingBatchId = e.MeltingBatchId,
                ObservationCode = e.ObservationCode,
                ObservationValue = e.ObservationValue,
                UomId = e.UomId,
                ObservedAt = e.ObservedAt,
                ObservedByUserId = e.ObservedByUserId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}