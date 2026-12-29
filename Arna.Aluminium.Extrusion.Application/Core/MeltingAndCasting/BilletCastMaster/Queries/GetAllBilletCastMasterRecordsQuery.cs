using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Queries;

public record GetAllBilletCastMasterRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<BilletCastMasterRecordDto>>;

public sealed class GetAllBilletCastMasterRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllBilletCastMasterRecordsQuery, List<BilletCastMasterRecordDto>>
{
    public async Task<List<BilletCastMasterRecordDto>> Handle(GetAllBilletCastMasterRecordsQuery request, CancellationToken ct)
    {
        var query = context.BilletCastMaster.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}