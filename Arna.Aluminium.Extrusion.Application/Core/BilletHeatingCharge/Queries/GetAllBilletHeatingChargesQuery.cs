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

namespace Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Queries;

public record GetAllBilletHeatingChargesQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? FilterByUserId = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<BilletHeatingChargeDto>>;

public class GetAllBilletHeatingChargesQueryHandler : IRequestHandler<GetAllBilletHeatingChargesQuery, List<BilletHeatingChargeDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetAllBilletHeatingChargesQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<BilletHeatingChargeDto>> Handle(GetAllBilletHeatingChargesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.BilletHeatingCharge.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) query = query.Where(e => request.AllowedBranchIds.Contains(e.BranchId));
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) query = query.Where(e => request.AllowedPlantIds.Contains(e.PlantId));
        if (request.FilterByUserId is int uid && uid > 0)
        {
            query = query.Where(e => e.IsActive && (e.OperatorUserId == uid || e.ClaimedByUserId == uid || e.SupervisorUserId == uid || e.CreatedBy == uid
                || (e.ProductionOperationId.HasValue && _context.JobCardWorker.AsNoTracking().Any(w => !w.IsDelete && w.IsActive && w.ProductionOperationId == e.ProductionOperationId.Value && w.UserId == uid && !w.AllocatedQuantity.HasValue))));
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(e => EF.Functions.Like(e.ChargeNo, $"{term}%") || (e.Remarks != null && e.Remarks.Contains(term)));
        }

        var projected = from e in query
                        join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sJ from s in sJ.DefaultIfEmpty()
                        join po in _context.ProductionOrder.AsNoTracking() on e.ProductionOrderId equals po.Id into poJ from po in poJ.DefaultIfEmpty()
                        join pop in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals pop.Id into popJ from pop in popJ.DefaultIfEmpty()
                        where !((s != null && s.StatusCode == "DRAFT" && !e.StartTime.HasValue)
                                && ((po != null && (po.IsDelete || !po.IsActive))
                                    || (e.ProductionOperationId.HasValue && pop != null && (pop.IsDelete || !pop.IsActive))
                                    || (_context.JobCard.AsNoTracking().Any(jc => jc.ProductionOrderId == e.ProductionOrderId && !jc.IsDelete)
                                        && !_context.JobCard.AsNoTracking().Any(jc => jc.ProductionOrderId == e.ProductionOrderId && !jc.IsDelete && jc.IsActive))))
                        join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on e.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join mi in _context.MaterialIssue.AsNoTracking() on e.MaterialIssueId equals mi.Id into miJ from mi in miJ.DefaultIfEmpty()
                        join fm in _context.Machine.AsNoTracking() on e.FurnaceMachineId equals fm.Id into fmJ from fm in fmJ.DefaultIfEmpty()
                        join sup in _context.Users.AsNoTracking() on e.SupervisorUserId equals sup.Id into supJ from sup in supJ.DefaultIfEmpty()
                        join op in _context.Users.AsNoTracking() on e.OperatorUserId equals op.Id into opJ from op in opJ.DefaultIfEmpty()
                        join cu in _context.Users.AsNoTracking() on e.ClaimedByUserId equals cu.Id into cuJ from cu in cuJ.DefaultIfEmpty()
                        join uom in _context.Uom.AsNoTracking() on e.ChargeWeightUomId equals uom.Id into uomJ from uom in uomJ.DefaultIfEmpty()
                        orderby e.CreatedOn descending
                        select new BilletHeatingChargeDto
                        {
                            Id = e.Id,
                            BranchId = e.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = e.PlantId,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            ChargeNo = e.ChargeNo,
                            ProductionOrderId = e.ProductionOrderId,
                            ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                            ProductionOperationId = e.ProductionOperationId,
                            MaterialIssueId = e.MaterialIssueId,
                            MaterialIssueNo = mi != null ? mi.IssueNo : string.Empty,
                            FurnaceMachineId = e.FurnaceMachineId,
                            FurnaceMachineCode = fm != null ? fm.MachineCode : string.Empty,
                            FurnaceMachineName = fm != null ? fm.MachineName : string.Empty,
                            SupervisorUserId = e.SupervisorUserId,
                            SupervisorUserName = sup != null ? (sup.FirstName + " " + sup.LastName).Trim() : null,
                            OperatorUserId = e.OperatorUserId,
                            OperatorUserName = op != null ? (op.FirstName + " " + op.LastName).Trim() : string.Empty,
                            TargetTemperature = e.TargetTemperature,
                            ActualTemperature = e.ActualTemperature,
                            TargetSoakTimeMinutes = e.TargetSoakTimeMinutes,
                            ActualSoakTimeMinutes = e.ActualSoakTimeMinutes,
                            StartTime = e.StartTime,
                            EndTime = e.EndTime,
                            ChargeWeight = e.ChargeWeight,
                            ChargeWeightUomId = e.ChargeWeightUomId,
                            ChargeWeightUomCode = uom != null ? uom.UomCode : string.Empty,
                            StatusId = e.StatusId,
                            StatusCode = s != null ? s.StatusCode : string.Empty,
                            StatusName = s != null ? s.StatusName : string.Empty,
                            IsFinalConfirmation = e.IsFinalConfirmation,
                            Remarks = e.Remarks,
                            ClaimedByUserId = e.ClaimedByUserId,
                            ClaimedByUserName = cu != null ? (cu.FirstName + " " + cu.LastName).Trim() : null,
                            ClaimedAtUtc = e.ClaimedAtUtc,
                            RowVersion = e.RowVersion,
                            IsActive = e.IsActive,
                            CreatedOn = e.CreatedOn,
                            UpdatedOn = e.UpdatedOn
                        };

        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? projected.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : projected.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);

        if (_guardService != null && items.Count > 0)
        {
            var caps = await _guardService.GetBilletHeatingCapabilitiesAsync(items.Select(c => c.Id).ToList(), cancellationToken);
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
