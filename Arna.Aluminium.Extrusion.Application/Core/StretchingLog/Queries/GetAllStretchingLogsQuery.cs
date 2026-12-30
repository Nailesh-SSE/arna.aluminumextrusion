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

namespace Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Queries;

public record GetAllStretchingLogsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? FilterByUserId = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<StretchingLogDto>>;

public class GetAllStretchingLogsQueryHandler : IRequestHandler<GetAllStretchingLogsQuery, List<StretchingLogDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetAllStretchingLogsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<StretchingLogDto>> Handle(GetAllStretchingLogsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.StretchingLog.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) query = query.Where(e => request.AllowedBranchIds.Contains(e.BranchId));
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) query = query.Where(e => request.AllowedPlantIds.Contains(e.PlantId));
        if (request.FilterByUserId is int uid && uid > 0)
        {
            query = query.Where(e => e.IsActive && (e.OperatorUserId == uid || e.ClaimedByUserId == uid || e.CreatedBy == uid
                || _context.JobCardWorker.AsNoTracking().Any(w => !w.IsDelete && w.IsActive && w.ProductionOperationId == e.ProductionOperationId && w.UserId == uid && !w.AllocatedQuantity.HasValue)));
        }

        var projected = from e in query
                        join pop in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals pop.Id into popJ from pop in popJ.DefaultIfEmpty()
                        join er in _context.ExtrusionRun.AsNoTracking() on e.ExtrusionRunId equals er.Id into erJ from er in erJ.DefaultIfEmpty()
                        where !((!e.StartTime.HasValue && !e.EndTime.HasValue && !e.IsFinalConfirmation)
                                && ((pop != null && (pop.IsDelete || !pop.IsActive)) || (er != null && (er.IsDelete || !er.IsActive))))
                        join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on e.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join pr in _context.ProcessMaster.AsNoTracking() on pop.ProcessId equals pr.Id into prJ from pr in prJ.DefaultIfEmpty()
                        join m in _context.Machine.AsNoTracking() on e.MachineId equals m.Id into mJ from m in mJ.DefaultIfEmpty()
                        join u in _context.Users.AsNoTracking() on e.OperatorUserId equals u.Id into uJ from u in uJ.DefaultIfEmpty()
                        join cu in _context.Users.AsNoTracking() on e.ClaimedByUserId equals cu.Id into cuJ from cu in cuJ.DefaultIfEmpty()
                        select new StretchingLogDto
                        {
                            Id = e.Id,
                            BranchId = e.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = e.PlantId,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            ExtrusionRunId = e.ExtrusionRunId,
                            ExtrusionRunNo = er != null ? er.RunNo : string.Empty,
                            MachineId = e.MachineId,
                            MachineName = m != null ? m.MachineName : string.Empty,
                            ProductionOperationId = e.ProductionOperationId,
                            OperationSummary = pop != null && pr != null ? $"Seq #{pop.SequenceNo} - {pr.ProcessName}" : $"Op #{e.ProductionOperationId}",
                            OperatorUserId = e.OperatorUserId,
                            OperatorEmployeeName = u != null ? (u.FirstName + " " + (u.LastName ?? "")).Trim() : string.Empty,
                            StartTime = e.StartTime,
                            EndTime = e.EndTime,
                            InputLengthMm = e.InputLengthMm,
                            OutputLengthMm = e.OutputLengthMm,
                            StretchPercent = e.StretchPercent,
                            InputWeight = e.InputWeight,
                            OutputWeight = e.OutputWeight,
                            IsFinalConfirmation = e.IsFinalConfirmation,
                            ClaimedByUserId = e.ClaimedByUserId,
                            ClaimedByUserName = cu != null ? (cu.FirstName + " " + (cu.LastName ?? "")).Trim() : null,
                            ClaimedAtUtc = e.ClaimedAtUtc,
                            RowVersion = e.RowVersion,
                            IsActive = e.IsActive,
                            CreatedOn = e.CreatedOn,
                            UpdatedOn = e.UpdatedOn
                        };

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            projected = projected.Where(x => EF.Functions.Like(x.ExtrusionRunNo, $"{term}%") || x.OperatorEmployeeName.Contains(term));
        }

        var ordered = projected.OrderByDescending(x => x.CreatedOn);
        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? ordered.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : ordered.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);

        if (_guardService != null && items.Count > 0)
        {
            var caps = await _guardService.GetStretchingLogCapabilitiesAsync(items.Select(l => l.Id).ToList(), cancellationToken);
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
