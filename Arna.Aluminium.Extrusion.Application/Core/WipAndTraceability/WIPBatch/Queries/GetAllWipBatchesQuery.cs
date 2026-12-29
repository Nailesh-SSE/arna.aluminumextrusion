using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Queries;

public record GetAllWipBatchesQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0) : IRequest<List<WipBatchDto>>;

public sealed class GetAllWipBatchesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllWipBatchesQuery, List<WipBatchDto>>
{
    public async Task<List<WipBatchDto>> Handle(GetAllWipBatchesQuery request, CancellationToken ct)
    {
        var query = context.WIPBatch.AsNoTracking().Where(w => !w.IsDelete);
        if (request.CompanyId > 0) query = query.Where(w => w.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(w => w.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(w => w.PlantId == request.PlantId);

        return await (from w in query
                      join pb in context.ProductionBatch.AsNoTracking() on w.ProductionBatchId equals pb.Id into pbg
                      from pb in pbg.DefaultIfEmpty()
                      join pr in context.ProcessMaster.AsNoTracking() on w.ProcessId equals pr.Id into prg
                      from pr in prg.DefaultIfEmpty()
                      join st in context.StatusMaster.AsNoTracking() on w.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby w.Id descending
                      select new WipBatchDto
                      {
                          Id = w.Id,
                          CompanyId = w.CompanyId,
                          BranchId = w.BranchId,
                          PlantId = w.PlantId,
                          WIPBatchNo = w.WIPBatchNo,
                          ProductionBatchId = w.ProductionBatchId,
                          ProductionBatchNo = pb != null ? pb.BatchNo : string.Empty,
                          ProductionOperationId = w.ProductionOperationId,
                          ProcessId = w.ProcessId,
                          ProcessName = pr != null ? pr.ProcessName : string.Empty,
                          WarehouseLocationId = w.WarehouseLocationId,
                          ProductionOutputId = w.ProductionOutputId,
                          Quantity = w.Quantity,
                          UomId = w.UomId,
                          Weight = w.Weight,
                          StatusId = w.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          ReceivedDateTime = w.ReceivedDateTime,
                          ClosedDateTime = w.ClosedDateTime,
                          RowVersion = w.RowVersion
                      }).Take(200).ToListAsync(ct);
    }
}
