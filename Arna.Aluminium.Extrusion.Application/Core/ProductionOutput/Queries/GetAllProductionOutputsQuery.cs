using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Queries;

public record GetAllProductionOutputsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? FilterByUserId = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<ProductionOutputDto>>;

public class GetAllProductionOutputsQueryHandler : IRequestHandler<GetAllProductionOutputsQuery, List<ProductionOutputDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    public GetAllProductionOutputsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<ProductionOutputDto>> Handle(GetAllProductionOutputsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ProductionOutput.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) query = query.Where(e => request.AllowedBranchIds.Contains(e.BranchId));
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) query = query.Where(e => request.AllowedPlantIds.Contains(e.PlantId));
        if (request.FilterByUserId is int uid && uid > 0)
            query = query.Where(e => e.OperatorUserId == uid || e.CreatedBy == uid);

        var projected = from e in query
                        join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sJ from s in sJ.DefaultIfEmpty()
                        join pop in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals pop.Id into popJ from pop in popJ.DefaultIfEmpty()
                        where !((s != null && (s.StatusCode == "PENDING" || s.StatusCode == "DRAFT"))
                                && pop != null && (pop.IsDelete || !pop.IsActive))
                        join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on e.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join pb in _context.ProductionBatch.AsNoTracking() on e.ProductionBatchId equals pb.Id into pbJ from pb in pbJ.DefaultIfEmpty()
                        join pr in _context.ProcessMaster.AsNoTracking() on pop.ProcessId equals pr.Id into prJ from pr in prJ.DefaultIfEmpty()
                        join uom in _context.Uom.AsNoTracking() on e.UomId equals uom.Id into uJ from uom in uJ.DefaultIfEmpty()
                        join loc in _context.WarehouseLocation.AsNoTracking() on e.WarehouseLocationId equals loc.Id into lJ from loc in lJ.DefaultIfEmpty()
                        join u in _context.Users.AsNoTracking() on e.OperatorUserId equals u.Id into u2J from u in u2J.DefaultIfEmpty()
                        select new ProductionOutputDto
                        {
                            Id = e.Id,
                            BranchId = e.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = e.PlantId,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            ProductionBatchId = e.ProductionBatchId,
                            BatchNo = pb != null ? pb.BatchNo : string.Empty,
                            ProductionOperationId = e.ProductionOperationId,
                            OperationSummary = pop != null && pr != null ? $"Seq #{pop.SequenceNo} - {pr.ProcessName}" : $"Op #{e.ProductionOperationId}",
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
                            StatusCode = s != null ? s.StatusCode : string.Empty,
                            StatusName = s != null ? s.StatusName : string.Empty,
                            CanEdit = !(s != null && s.StatusCode == "POSTED"),
                            CanDelete = !(s != null && s.StatusCode == "POSTED"),
                            CanToggleActive = !(s != null && s.StatusCode == "POSTED"),
                            ActionLockReason = (s != null && s.StatusCode == "POSTED") ? "Posted Production Output cannot be edited or deleted." : null,
                            IsActive = e.IsActive,
                            CreatedOn = e.CreatedOn,
                            UpdatedOn = e.UpdatedOn
                        };

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            projected = projected.Where(x => EF.Functions.Like(x.BatchNo, $"{term}%") ||
                                             (x.OperatorUserName != null && x.OperatorUserName.Contains(term)));
        }

        var ordered = projected.OrderByDescending(x => x.OutputDateTime);
        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? ordered.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : ordered.Take(DefaultMaxRows);

        return await paged.ToListAsync(cancellationToken);
    }
}
