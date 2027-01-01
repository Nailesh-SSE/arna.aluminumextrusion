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

namespace Arna.Aluminium.Extrusion.Application.Core.DieTrial.Queries;

public record GetAllDieTrialsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<DieTrialDto>>;

public class GetAllDieTrialsQueryHandler : IRequestHandler<GetAllDieTrialsQuery, List<DieTrialDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllDieTrialsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<DieTrialDto>> Handle(GetAllDieTrialsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.DieTrial
            .AsNoTracking()
            .Where(d => !d.IsDelete);

        if (request.BranchId > 0)
            query = query.Where(d => d.BranchId == request.BranchId);
        else if (request.AllowedBranchIds != null)
            query = query.Where(d => request.AllowedBranchIds.Contains(d.BranchId));

        if (request.PlantId > 0)
            query = query.Where(d => d.PlantId == request.PlantId);
        else if (request.AllowedPlantIds != null && request.AllowedPlantIds.Any())
            query = query.Where(d => request.AllowedPlantIds.Contains(d.PlantId));

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(d => EF.Functions.Like(d.TrialNo, $"{term}%") || (d.Remarks != null && d.Remarks.Contains(term)));
        }

        var projected = from d in query
                           join c in _context.Branch.AsNoTracking() on d.BranchId equals c.Id into compJoin
                           from c in compJoin.DefaultIfEmpty()
                           join p in _context.Plant.AsNoTracking() on d.PlantId equals p.Id into plantJoin
                           from p in plantJoin.DefaultIfEmpty()
                           join dm in _context.DieMaster.AsNoTracking() on d.DieId equals dm.Id into dmJoin
                           from dm in dmJoin.DefaultIfEmpty()
                           join prep in _context.DiePreparation.AsNoTracking() on d.DiePreparationId equals prep.Id into prepJoin
                           from prep in prepJoin.DefaultIfEmpty()
                           join tfr in _context.TechnicalFeasibilityReview.AsNoTracking() on d.TechnicalFeasibilityReviewId equals tfr.Id into tfrJoin
                           from tfr in tfrJoin.DefaultIfEmpty()
                           join prior in _context.DieTrial.AsNoTracking() on d.RetestOfDieTrialId equals prior.Id into priorJoin
                           from prior in priorJoin.DefaultIfEmpty()
                           join u in _context.Users.AsNoTracking() on d.PerformedByUserId equals u.Id into uJoin
                           from u in uJoin.DefaultIfEmpty()
                           join s in _context.StatusMaster.AsNoTracking() on d.ResultStatusId equals s.Id into sJoin
                           from s in sJoin.DefaultIfEmpty()
                           join loc in _context.WarehouseLocation.AsNoTracking() on d.LocationId equals loc.Id into locJoin
                           from loc in locJoin.DefaultIfEmpty()
                           join rc in _context.ReasonCode.AsNoTracking() on d.ReasonCodeId equals rc.Id into rcJoin
                           from rc in rcJoin.DefaultIfEmpty()
                           where !(prep != null && (prep.IsDelete || !prep.IsActive) && s != null && (s.StatusCode == "PENDING" || s.StatusCode == "DRAFT"))
                           orderby d.CreatedOn descending
                           select new DieTrialDto
                           {
                               Id = d.Id,
                               RecoveryToken = d.RecoveryToken,
                               TrialNo = d.TrialNo,
                               BranchId = d.BranchId,
                               BranchName = c != null ? c.Name : string.Empty,
                               PlantId = d.PlantId,
                               PlantName = p != null ? p.PlantName : string.Empty,
                               DieId = d.DieId,
                               DieCode = dm != null ? dm.DieCode : null,
                               DieName = dm != null ? dm.DieName : null,
                               DiePreparationId = d.DiePreparationId,
                               PreparationNo = prep != null ? prep.PreparationNo : string.Empty,
                               TechnicalFeasibilityReviewId = d.TechnicalFeasibilityReviewId ?? 0,
                               ReviewNo = tfr != null ? tfr.ReviewNo : string.Empty,
                               LocationId = d.LocationId,
                               LocationCode = loc != null ? loc.LocationCode : null,
                               LocationName = loc != null ? loc.LocationName : null,
                               TrialDate = d.TrialDate,
                               PerformedByUserId = d.PerformedByUserId,
                               PerformedByUserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : string.Empty,
                               ResultStatusId = d.ResultStatusId,
                               StatusCode = s != null ? s.StatusCode : string.Empty,
                               StatusName = s != null ? s.StatusName : string.Empty,
                               RetestOfDieTrialId = d.RetestOfDieTrialId,
                               RetestOfTrialNo = prior != null ? prior.TrialNo : null,
                               CorrectionRequired = d.CorrectionRequired,
                               DirectPreparationRequired = d.DirectPreparationRequired,
                               RemakeRequired = d.RemakeRequired,
                               IsDieBroken = d.IsDieBroken,
                               HasPass = d.HasPass,
                               HasBrock = d.HasBrock,
                               ReasonCodeId = d.ReasonCodeId,
                               ReasonCode = rc != null ? rc.Code : null,
                               ReasonName = rc != null ? rc.ReasonName : null,
                               Remarks = d.Remarks,
                               IsActive = d.IsActive,
                               CreatedOn = d.CreatedOn,
                               UpdatedOn = d.UpdatedOn
                           };

        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? projected.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : projected.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);

        var caps = _guardService != null && items.Count > 0
            ? await _guardService.GetDieTrialCapabilitiesAsync(items.Select(i => i.Id).ToList(), cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        foreach (var item in items)
        {
            if (caps.TryGetValue(item.Id, out var cap))
            {
                item.CanEdit = cap.CanEdit;
                item.CanDelete = cap.CanDelete;
                item.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
                item.ActionLockReason = cap.ActionLockReason;
            }
        }

        return items;
    }
}
