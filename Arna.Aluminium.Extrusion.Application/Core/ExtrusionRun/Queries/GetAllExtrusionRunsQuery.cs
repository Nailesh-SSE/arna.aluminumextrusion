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

namespace Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Queries;

public record GetAllExtrusionRunsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? FilterByUserId = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<ExtrusionRunDto>>;

public class GetAllExtrusionRunsQueryHandler : IRequestHandler<GetAllExtrusionRunsQuery, List<ExtrusionRunDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetAllExtrusionRunsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<ExtrusionRunDto>> Handle(GetAllExtrusionRunsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ExtrusionRun.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) query = query.Where(e => request.AllowedBranchIds.Contains(e.BranchId));
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) query = query.Where(e => request.AllowedPlantIds.Contains(e.PlantId));
        if (request.FilterByUserId is int uid && uid > 0)
        {
            query = query.Where(e => e.IsActive && (e.OperatorUserId == uid || e.ClaimedByUserId == uid || e.SupervisorUserId == uid || e.CreatedBy == uid
                || _context.JobCardWorker.AsNoTracking().Any(w => !w.IsDelete && w.IsActive && w.ProductionOperationId == e.ProductionOperationId && w.UserId == uid && !w.AllocatedQuantity.HasValue)));
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(e => EF.Functions.Like(e.RunNo, $"{term}%"));
        }

        var projected = from e in query
                        join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sJ from s in sJ.DefaultIfEmpty()
                        join pop in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals pop.Id into popJ from pop in popJ.DefaultIfEmpty()
                        where !((s != null && s.StatusCode == "DRAFT") && pop != null && (pop.IsDelete || !pop.IsActive))
                        join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on e.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join m in _context.Machine.AsNoTracking() on e.PressMachineId equals m.Id into mJ from m in mJ.DefaultIfEmpty()
                        join dm in _context.DieMaster.AsNoTracking() on e.DieId equals dm.Id into dmJ from dm in dmJ.DefaultIfEmpty()
                        join op in _context.Users.AsNoTracking() on e.OperatorUserId equals op.Id into opJ from op in opJ.DefaultIfEmpty()
                        join sup in _context.Users.AsNoTracking() on e.SupervisorUserId equals sup.Id into supJ from sup in supJ.DefaultIfEmpty()
                        join cu in _context.Users.AsNoTracking() on e.ClaimedByUserId equals cu.Id into cuJ from cu in cuJ.DefaultIfEmpty()
                        join pr in _context.ProcessMaster.AsNoTracking() on pop.ProcessId equals pr.Id into prJ from pr in prJ.DefaultIfEmpty()
                        orderby e.CreatedOn descending
                        select new ExtrusionRunDto
                        {
                            Id = e.Id,
                            BranchId = e.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = e.PlantId,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            RunNo = e.RunNo,
                            PressMachineId = e.PressMachineId,
                            PressMachineCode = m != null ? m.MachineCode : string.Empty,
                            PressMachineName = m != null ? m.MachineName : string.Empty,
                            DieId = e.DieId,
                            DieCode = dm != null ? dm.DieCode : string.Empty,
                            DieName = dm != null ? dm.DieName : string.Empty,
                            OperatorUserId = e.OperatorUserId,
                            OperatorUserName = op != null ? (op.FirstName + " " + op.LastName).Trim() : null,
                            SupervisorUserId = e.SupervisorUserId,
                            SupervisorUserName = sup != null ? (sup.FirstName + " " + sup.LastName).Trim() : null,
                            StatusId = e.StatusId,
                            StatusCode = s != null ? s.StatusCode : string.Empty,
                            StatusName = s != null ? s.StatusName : string.Empty,
                            ProductionOperationId = e.ProductionOperationId,
                            OperationSummary = pop != null && pr != null ? $"Seq #{pop.SequenceNo} - {pr.ProcessName}" : $"Op #{e.ProductionOperationId}",
                            PressBilletDiameter = e.PressBilletDiameter,
                            BilletLengthMm = e.BilletLengthMm,
                            PressExitTemperature = e.PressExitTemperature,
                            IsFinalConfirmation = e.IsFinalConfirmation,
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
            var caps = await _guardService.GetExtrusionRunCapabilitiesAsync(items.Select(r => r.Id).ToList(), cancellationToken);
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
