using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Queries;

public record GetBilletCastMasterByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<BilletCastMasterRecordDto>>;

public sealed class GetBilletCastMasterByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBilletCastMasterByIdQuery, Result<BilletCastMasterRecordDto>>
{
    public async Task<Result<BilletCastMasterRecordDto>> Handle(GetBilletCastMasterByIdQuery request, CancellationToken ct)
    {
        var query = context.BilletCastMaster.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new BilletCastMasterRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BilletCode = e.BilletCode,
                AlloyId = e.AlloyId,
                DiameterMm = e.DiameterMm,
                StandardLengthMm = e.StandardLengthMm,
                Description = e.Description,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<BilletCastMasterRecordDto>.Success(dto)
            : Result<BilletCastMasterRecordDto>.Failure("BilletCastMaster record not found.");
    }
}