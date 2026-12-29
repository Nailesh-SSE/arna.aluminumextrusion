using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Queries;

public record GetCastingRejectionByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<CastingRejectionRecordDto>>;

public sealed class GetCastingRejectionByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetCastingRejectionByIdQuery, Result<CastingRejectionRecordDto>>
{
    public async Task<Result<CastingRejectionRecordDto>> Handle(GetCastingRejectionByIdQuery request, CancellationToken ct)
    {
        var query = context.CastingRejection.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<CastingRejectionRecordDto>.Success(dto)
            : Result<CastingRejectionRecordDto>.Failure("CastingRejection record not found.");
    }
}