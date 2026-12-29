using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Queries;

public record GetProductionOutputByIdQuery(int Id) : IRequest<ProductionOutputDto?>;

public class GetProductionOutputByIdQueryHandler : IRequestHandler<GetProductionOutputByIdQuery, ProductionOutputDto?>
{
    private readonly IApplicationDbContext _context;
    public GetProductionOutputByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ProductionOutputDto?> Handle(GetProductionOutputByIdQuery request, CancellationToken cancellationToken)
    {
        return await (from e in _context.ProductionOutput.AsNoTracking()
                      where e.Id == request.Id && !e.IsDelete
                      join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                      join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                      join pb in _context.ProductionBatch.AsNoTracking() on e.ProductionBatchId equals pb.Id into pbj from pb in pbj.DefaultIfEmpty()
                      join op in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals op.Id into opj from op in opj.DefaultIfEmpty()
                      join pr in _context.ProcessMaster.AsNoTracking() on op.ProcessId equals pr.Id into prj from pr in prj.DefaultIfEmpty()
                      join u in _context.Users.AsNoTracking() on e.OperatorUserId equals u.Id into uj from u in uj.DefaultIfEmpty()
                      join uom in _context.Uom.AsNoTracking() on e.UomId equals uom.Id into uomj from uom in uomj.DefaultIfEmpty()
                      join loc in _context.WarehouseLocation.AsNoTracking() on e.WarehouseLocationId equals loc.Id into locj from loc in locj.DefaultIfEmpty()
                      join st in _context.StatusMaster.AsNoTracking() on e.StatusId equals st.Id into stj from st in stj.DefaultIfEmpty()
                      select new ProductionOutputDto
                      {
                          Id = e.Id,
                          BranchId = e.BranchId,
                          BranchName = c != null ? c.Name : string.Empty,
                          PlantId = e.PlantId,
                          PlantName = p != null ? p.PlantName : string.Empty,
                          ProductionBatchId = e.ProductionBatchId,
                          BatchNo = pb != null ? pb.BatchNo : string.Empty,
                          ProductionOperationId = e.ProductionOperationId,
                          OperationSummary = op != null && pr != null ? $"Seq #{op.SequenceNo} - {pr.ProcessName}" : $"Op #{e.ProductionOperationId}",
                          OperatorUserId = e.OperatorUserId,
                          OperatorUserName = u != null ? (u.FirstName + " " + (u.LastName ?? "")).Trim() : null,
                          Quantity = e.Quantity,
                          UomId = e.UomId,
                          UomCode = uom != null ? uom.UomCode : string.Empty,
                          Weight = e.Weight,
                          OutputDateTime = e.OutputDateTime,
                          WarehouseLocationId = e.WarehouseLocationId,
                          WarehouseLocationName = loc != null ? loc.LocationName : null,
                          StatusId = e.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty,
                          StatusName = st != null ? st.StatusName : string.Empty,
                          IsActive = e.IsActive,
                          CreatedOn = e.CreatedOn,
                          UpdatedOn = e.UpdatedOn
                      })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
