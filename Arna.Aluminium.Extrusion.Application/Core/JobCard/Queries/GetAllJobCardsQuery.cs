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

namespace Arna.Aluminium.Extrusion.Application.Core.JobCard.Queries;

public record GetAllJobCardsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? FilterByUserId = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<JobCardDto>>;

public class GetAllJobCardsQueryHandler : IRequestHandler<GetAllJobCardsQuery, List<JobCardDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetAllJobCardsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<JobCardDto>> Handle(GetAllJobCardsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.JobCard.AsNoTracking().Where(e => !e.IsDelete);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null) query = query.Where(e => request.AllowedBranchIds.Contains(e.BranchId));
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any()) query = query.Where(e => request.AllowedPlantIds.Contains(e.PlantId));
        if (request.FilterByUserId is int uid && uid > 0)
        {
            query = query.Where(e => e.IsActive && (e.AssignedUserId == uid
                || e.SupervisorUserId == uid
                || e.TeamHeadUserId == uid
                || e.CreatedBy == uid
                || _context.JobCardWorker.AsNoTracking().Any(w => !w.IsDelete && w.IsActive && w.JobCardId == e.Id && w.UserId == uid)));
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(e => EF.Functions.Like(e.JobCardNo, $"{term}%"));
        }

        var projected = from e in query
                        join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sJ from s in sJ.DefaultIfEmpty()
                        join po in _context.ProductionOrder.AsNoTracking() on e.ProductionOrderId equals po.Id into poJ from po in poJ.DefaultIfEmpty()
                        where !((s != null && (s.StatusCode == "DRAFT" || s.StatusCode == "ASSIGNED"))
                                && ((po != null && (po.IsDelete || !po.IsActive))
                                    || (_context.JobCardOperation.AsNoTracking().Any(jco => jco.JobCardId == e.Id && !jco.IsDelete && jco.IsActive)
                                        && !_context.JobCardOperation.AsNoTracking()
                                            .Join(_context.ProductionOperation.AsNoTracking(), jco => jco.ProductionOperationId, op => op.Id, (jco, op) => new { jco, op })
                                            .Any(x => x.jco.JobCardId == e.Id && !x.jco.IsDelete && x.jco.IsActive && !x.op.IsDelete && x.op.IsActive))))
                        join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cJ from c in cJ.DefaultIfEmpty()
                        join pl in _context.Plant.AsNoTracking() on e.PlantId equals pl.Id into plJ from pl in plJ.DefaultIfEmpty()
                        join au in _context.Users.AsNoTracking() on e.AssignedUserId equals au.Id into auJ from au in auJ.DefaultIfEmpty()
                        join sup in _context.Users.AsNoTracking() on e.SupervisorUserId equals sup.Id into supJ from sup in supJ.DefaultIfEmpty()
                        join th in _context.Users.AsNoTracking() on e.TeamHeadUserId equals th.Id into thJ from th in thJ.DefaultIfEmpty()
                        orderby e.CreatedOn descending
                        select new JobCardDto
                        {
                            Id = e.Id,
                            BranchId = e.BranchId,
                            BranchName = c != null ? c.Name : string.Empty,
                            PlantId = e.PlantId,
                            PlantName = pl != null ? pl.PlantName : string.Empty,
                            ProductionOrderId = e.ProductionOrderId,
                            ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                            JobCardNo = e.JobCardNo,
                            AssignedUserId = e.AssignedUserId,
                            AssignedUserName = au != null ? (au.FirstName + " " + au.LastName).Trim() : null,
                            SupervisorUserId = e.SupervisorUserId,
                            SupervisorUserName = sup != null ? (sup.FirstName + " " + sup.LastName).Trim() : null,
                            TeamHeadUserId = e.TeamHeadUserId,
                            TeamHeadUserName = th != null ? (th.FirstName + " " + th.LastName).Trim() : null,
                            StatusId = e.StatusId,
                            StatusCode = s != null ? s.StatusCode : string.Empty,
                            StatusName = s != null ? s.StatusName : string.Empty,
                            IsActive = e.IsActive,
                            RowVersion = e.RowVersion,
                            CreatedOn = e.CreatedOn,
                            UpdatedOn = e.UpdatedOn
                        };

        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? projected.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : projected.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);
        if (items.Count == 0)
            return items;

        var jobCardIds = items.Select(e => e.Id).ToList();
        var opTimings = await _context.JobCardOperation.AsNoTracking()
            .Where(jco => jobCardIds.Contains(jco.JobCardId) && !jco.IsDelete && jco.IsActive)
            .Join(
                _context.ProductionOperation.AsNoTracking().Where(op => !op.IsDelete),
                jco => jco.ProductionOperationId,
                op => op.Id,
                (jco, op) => new { jco.JobCardId, op.PlannedStart, op.PlannedEnd, op.ActualStart, op.ActualEnd })
            .ToListAsync(cancellationToken);

        var timingsByJobCard = opTimings
            .GroupBy(x => x.JobCardId)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    PlannedStart = g.Min(x => x.PlannedStart),
                    PlannedEnd = g.Max(x => x.PlannedEnd),
                    ActualStart = g.Min(x => x.ActualStart),
                    ActualEnd = g.Max(x => x.ActualEnd)
                });

        var caps = _guardService != null
            ? await _guardService.GetJobCardCapabilitiesAsync(jobCardIds, cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        foreach (var dto in items)
        {
            if (timingsByJobCard.TryGetValue(dto.Id, out var timing))
            {
                dto.PlannedStart = timing.PlannedStart;
                dto.PlannedEnd = timing.PlannedEnd;
                dto.ActualStart = timing.ActualStart;
                dto.ActualEnd = timing.ActualEnd;
            }
            if (caps.TryGetValue(dto.Id, out var cap))
            {
                dto.CanEdit = cap.CanEdit;
                dto.CanDelete = cap.CanDelete;
                dto.CanToggleActive = cap.CanToggleActive;
                dto.ActionLockReason = cap.ActionLockReason;
            }
        }

        return items;
    }
}
