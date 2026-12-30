using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;

public record GetAllProductionOperationsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? FilterByUserId = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<ProductionOperationDto>>;

public class GetAllProductionOperationsQueryHandler : IRequestHandler<GetAllProductionOperationsQuery, List<ProductionOperationDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetAllProductionOperationsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<ProductionOperationDto>> Handle(GetAllProductionOperationsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ProductionOperation.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) query = query.Where(e => request.AllowedBranchIds.Contains(e.BranchId));
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) query = query.Where(e => request.AllowedPlantIds.Contains(e.PlantId));
        if (request.FilterByUserId is int uid && uid > 0)
        {
            query = query.Where(e => e.IsActive && (e.CreatedBy == uid
                || _context.ProductionOperationOperator.AsNoTracking().Any(op => !op.IsDelete && op.IsActive && op.ProductionOperationId == e.Id && op.UserId == uid)
                || _context.JobCardWorker.AsNoTracking().Any(w => !w.IsDelete && w.IsActive && w.ProductionOperationId == e.Id && w.UserId == uid)));
        }

        var projected = from e in query
                        join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sJ from s in sJ.DefaultIfEmpty()
                        join poi in _context.ProductionOrderItem.AsNoTracking() on e.ProductionOrderItemId equals poi.Id into poiJ from poi in poiJ.DefaultIfEmpty()
                        join po in _context.ProductionOrder.AsNoTracking() on poi.ProductionOrderId equals po.Id into poJ from po in poJ.DefaultIfEmpty()
                        where !((s != null && (s.StatusCode == "NOT_STARTED" || s.StatusCode == "PENDING" || s.StatusCode == "DRAFT"))
                                && po != null && (po.IsDelete || !po.IsActive))
                        join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on e.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join itm in _context.ItemMaster.AsNoTracking() on poi.ItemId equals itm.Id into itmJ from itm in itmJ.DefaultIfEmpty()
                        join pr in _context.ProcessMaster.AsNoTracking() on e.ProcessId equals pr.Id into prJ from pr in prJ.DefaultIfEmpty()
                        join m in _context.Machine.AsNoTracking() on e.MachineId equals m.Id into mJ from m in mJ.DefaultIfEmpty()
                        select new ProductionOperationDto
                        {
                            Id = e.Id,
                            BranchId = e.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = e.PlantId,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            ProductionOrderItemId = e.ProductionOrderItemId,
                            ProductionOrderId = poi != null ? poi.ProductionOrderId : 0,
                            ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                            LineNo = poi != null ? poi.LineNo : 0,
                            ItemCode = itm != null ? itm.ItemCode : string.Empty,
                            ItemName = itm != null ? itm.ItemName : string.Empty,
                            ProcessRouteStepId = e.ProcessRouteStepId,
                            SequenceNo = e.SequenceNo,
                            ProcessId = e.ProcessId,
                            ProcessCode = pr != null ? pr.ProcessCode : string.Empty,
                            ProcessName = pr != null ? pr.ProcessName : string.Empty,
                            MachineId = e.MachineId,
                            MachineCode = m != null ? m.MachineCode : null,
                            MachineName = m != null ? m.MachineName : null,
                            StatusId = e.StatusId,
                            StatusCode = s != null ? s.StatusCode : string.Empty,
                            StatusName = s != null ? s.StatusName : string.Empty,
                            PlannedStart = e.PlannedStart,
                            PlannedEnd = e.PlannedEnd,
                            ActualStart = e.ActualStart,
                            ActualEnd = e.ActualEnd,
                            ScheduleStatus = e.ScheduleStatus,
                            VarianceMinutes = e.VarianceMinutes,
                            StartScheduleStatus = e.StartScheduleStatus,
                            FinishScheduleStatus = e.FinishScheduleStatus,
                            StartVarianceMinutes = e.StartVarianceMinutes,
                            FinishVarianceMinutes = e.FinishVarianceMinutes,
                            IsActive = e.IsActive,
                            CreatedOn = e.CreatedOn,
                            UpdatedOn = e.UpdatedOn
                        };

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            projected = projected.Where(x => EF.Functions.Like(x.ProductionOrderNo, $"{term}%") ||
                                             x.ProcessName.Contains(term) ||
                                             x.ItemName.Contains(term));
        }

        var ordered = projected.OrderByDescending(x => x.CreatedOn).ThenBy(x => x.SequenceNo);
        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? ordered.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : ordered.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);

        if (_guardService != null && items.Count > 0)
        {
            var caps = await _guardService.GetProductionOperationCapabilitiesAsync(items.Select(o => o.Id).ToList(), cancellationToken);
            foreach (var dto in items)
            {
                if (caps.TryGetValue(dto.Id, out var cap))
                {
                    dto.CanEdit = cap.CanEdit;
                    dto.CanDelete = cap.CanDelete;
                    dto.CanToggleActive = cap.CanToggleActive;
                    dto.ActionLockReason = cap.ActionLockReason;
                }
            }
        }

        return items;
    }
}
