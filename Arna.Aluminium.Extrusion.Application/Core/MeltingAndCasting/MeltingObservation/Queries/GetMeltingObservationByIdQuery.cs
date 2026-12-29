using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Queries;

public record GetMeltingObservationByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<MeltingObservationRecordDto>>;

public sealed class GetMeltingObservationByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMeltingObservationByIdQuery, Result<MeltingObservationRecordDto>>
{
    public async Task<Result<MeltingObservationRecordDto>> Handle(GetMeltingObservationByIdQuery request, CancellationToken ct)
    {
        var query = context.MeltingObservation.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<MeltingObservationRecordDto>.Success(dto)
            : Result<MeltingObservationRecordDto>.Failure("MeltingObservation record not found.");
    }
}