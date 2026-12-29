using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Queries;

public record GetAllCastingBatchesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<CastingBatchDto>>;

public sealed class GetAllCastingBatchesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllCastingBatchesQuery, List<CastingBatchDto>>
{
    public async Task<List<CastingBatchDto>> Handle(GetAllCastingBatchesQuery request, CancellationToken ct)
    {
        var query = context.CastingBatch.AsNoTracking().Where(c => !c.IsDelete);
        if (request.CompanyId > 0) query = query.Where(c => c.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(c => c.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(c => c.PlantId == request.PlantId);

        return await query.OrderByDescending(c => c.Id)
            .Select(c => new CastingBatchDto
            {
                Id = c.Id,
                BatchNo = c.BatchNo,
                MachineId = c.MachineId,
                AlloyId = c.AlloyId,
                BilletCastMasterId = c.BilletCastMasterId,
                Weight = c.Weight,
                LossWeight = c.LossWeight,
                OutputLotId = c.OutputLotId,
                StatusId = c.StatusId
            }).Take(200).ToListAsync(ct);
    }
}
