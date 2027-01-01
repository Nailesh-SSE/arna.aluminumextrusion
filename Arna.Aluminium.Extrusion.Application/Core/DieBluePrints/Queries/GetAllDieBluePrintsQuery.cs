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

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Queries;

public record GetAllDieBluePrintsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<DieBluePrintsDto>>;

public class GetAllDieBluePrintsQueryHandler : IRequestHandler<GetAllDieBluePrintsQuery, List<DieBluePrintsDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllDieBluePrintsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<DieBluePrintsDto>> Handle(GetAllDieBluePrintsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.DieBluePrints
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
            query = query.Where(d => EF.Functions.Like(d.DevelopmentNo, $"{term}%") || (d.Remarks != null && d.Remarks.Contains(term)));
        }

        var projected = from d in query
                           join c in _context.Branch.AsNoTracking() on d.BranchId equals c.Id into compJoin
                           from c in compJoin.DefaultIfEmpty()
                           join p in _context.Plant.AsNoTracking() on d.PlantId equals p.Id into plantJoin
                           from p in plantJoin.DefaultIfEmpty()
                           join prof in _context.ProfileMaster.AsNoTracking() on d.ProfileId equals prof.Id into profJoin
                           from prof in profJoin.DefaultIfEmpty()
                           join tfr in _context.TechnicalFeasibilityReview.AsNoTracking() on d.TechnicalFeasibilityReviewId equals tfr.Id into tfrJoin
                           from tfr in tfrJoin.DefaultIfEmpty()
                           join dm in _context.DieMaster.AsNoTracking() on d.DieId equals dm.Id into dmJoin
                           from dm in dmJoin.DefaultIfEmpty()
                           join u in _context.Users.AsNoTracking() on d.RequestedByUserId equals u.Id into uJoin
                           from u in uJoin.DefaultIfEmpty()
                           join s in _context.StatusMaster.AsNoTracking() on d.StatusId equals s.Id into sJoin
                           from s in sJoin.DefaultIfEmpty()
                           where !(tfr != null && (tfr.IsDelete || !tfr.IsActive) && s != null && (s.StatusCode == "PENDING" || s.StatusCode == "DRAFT"))
                           orderby d.CreatedOn descending
                           select new DieBluePrintsDto
                           {
                               Id = d.Id,
                               DevelopmentNo = d.DevelopmentNo,
                               BranchId = d.BranchId,
                               BranchName = c != null ? c.Name : string.Empty,
                               PlantId = d.PlantId,
                               PlantName = p != null ? p.PlantName : string.Empty,
                               DieBluePrintsImage = d.DieBluePrintsImage,
                               TechnicalFeasibilityReviewId = d.TechnicalFeasibilityReviewId,
                               ReviewNo = tfr != null ? tfr.ReviewNo : string.Empty,
                               ProfileId = d.ProfileId,
                               ProfileCode = prof != null ? prof.ProfileCode : string.Empty,
                               ProfileName = prof != null ? prof.ProfileName : string.Empty,
                               DieId = d.DieId,
                               DieCode = dm != null ? dm.DieCode : null,
                               DieName = dm != null ? dm.DieName : null,
                               DevelopmentType = d.DevelopmentType,
                               RequestedByUserId = d.RequestedByUserId,
                               RequestedByUserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : string.Empty,
                               StatusId = d.StatusId,
                               StatusCode = s != null ? s.StatusCode : string.Empty,
                               StatusName = s != null ? s.StatusName : string.Empty,
                               RequiredDate = d.RequiredDate,
                               Remarks = d.Remarks,
                               RequestedCorrection = d.RequestedCorrection,
                               HasReadyForPreparation = d.HasReadyForPreparation,
                               DieBluePrintsDocument = d.DieBluePrintsDocument,
                               IsActive = d.IsActive,
                               CreatedOn = d.CreatedOn,
                               UpdatedOn = d.UpdatedOn
                           };

        var paged = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? projected.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : projected.Take(DefaultMaxRows);

        var items = await paged.ToListAsync(cancellationToken);

        var caps = _guardService != null && items.Count > 0
            ? await _guardService.GetDieBluePrintsCapabilitiesAsync(items.Select(i => i.Id).ToList(), cancellationToken)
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
