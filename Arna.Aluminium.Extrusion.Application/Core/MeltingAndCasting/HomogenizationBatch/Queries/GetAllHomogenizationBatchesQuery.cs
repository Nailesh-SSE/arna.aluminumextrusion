using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Queries;

public record GetAllHomogenizationBatchesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<HomogenizationBatchDto>>;

public sealed class GetAllHomogenizationBatchesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllHomogenizationBatchesQuery, List<HomogenizationBatchDto>>
{
    public async Task<List<HomogenizationBatchDto>> Handle(GetAllHomogenizationBatchesQuery request, CancellationToken ct)
    {
        var query = context.HomogenizationBatch.AsNoTracking().Where(h => !h.IsDelete);
        if (request.CompanyId > 0) query = query.Where(h => h.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(h => h.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(h => h.PlantId == request.PlantId);

        return await query.OrderByDescending(h => h.Id)
            .Select(h => new HomogenizationBatchDto
            {
                Id = h.Id,
                BatchNo = h.BatchNo,
                FurnaceMachineProcessId = h.FurnaceMachineProcessId,
                TargetTemperature = h.TargetTemperature,
                TargetSoakTimeMinutes = h.TargetSoakTimeMinutes,
                StatusId = h.StatusId
            }).Take(200).ToListAsync(ct);
    }
}
