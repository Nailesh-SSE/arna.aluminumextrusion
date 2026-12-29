using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Queries;

public record GetAllMeltingBatchesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<MeltingBatchDto>>;

public sealed class GetAllMeltingBatchesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllMeltingBatchesQuery, List<MeltingBatchDto>>
{
    public async Task<List<MeltingBatchDto>> Handle(GetAllMeltingBatchesQuery request, CancellationToken ct)
    {
        var query = context.MeltingBatch.AsNoTracking().Where(m => !m.IsDelete);
        if (request.CompanyId > 0) query = query.Where(m => m.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(m => m.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(m => m.PlantId == request.PlantId);

        return await (from m in query
                      join st in context.StatusMaster.AsNoTracking() on m.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby m.Id descending
                      select new MeltingBatchDto
                      {
                          Id = m.Id,
                          Code = m.Code,
                          HeatNo = m.HeatNo,
                          MachineId = m.MachineId,
                          TargetAlloyId = m.TargetAlloyId,
                          TotalInputWeight = m.TotalInputWeight,
                          TotalOutputWeight = m.TotalOutputWeight,
                          RejectedWeight = m.RejectedWeight,
                          StatusId = m.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty
                      }).Take(200).ToListAsync(ct);
    }
}
