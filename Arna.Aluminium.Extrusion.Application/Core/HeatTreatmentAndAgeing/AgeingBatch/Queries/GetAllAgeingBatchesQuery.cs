using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Queries;

public record GetAllAgeingBatchesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0) : IRequest<List<AgeingBatchDto>>;

public sealed class GetAllAgeingBatchesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllAgeingBatchesQuery, List<AgeingBatchDto>>
{
    public async Task<List<AgeingBatchDto>> Handle(GetAllAgeingBatchesQuery request, CancellationToken ct)
    {
        var query = context.AgeingBatch.AsNoTracking().Where(b => !b.IsDelete);
        if (request.CompanyId > 0) query = query.Where(b => b.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(b => b.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(b => b.PlantId == request.PlantId);

        return await (from b in query
                      join st in context.StatusMaster.AsNoTracking() on b.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby b.Id descending
                      select new AgeingBatchDto
                      {
                          Id = b.Id,
                          Code = b.Code,
                          AgeingPlanId = b.AgeingPlanId,
                          FurnaceId = b.FurnaceId,
                          StartTime = b.StartTime,
                          EndTime = b.EndTime,
                          TargetTemperature = b.TargetTemperature,
                          ActualPeakTemperature = b.ActualPeakTemperature,
                          ActualSoakTimeMinutes = b.ActualSoakTimeMinutes,
                          StatusId = b.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          ItemCount = context.AgeingBatchItem.Count(i => i.AgeingBatchId == b.Id && !i.IsDelete)
                      }).Take(200).ToListAsync(ct);
    }
}
