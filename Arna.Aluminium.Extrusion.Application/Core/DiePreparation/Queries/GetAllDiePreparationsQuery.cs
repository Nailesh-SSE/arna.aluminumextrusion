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

namespace Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Queries;

public record GetAllDiePreparationsQuery(
    int BranchId = 0,
    int PlantId = 0,
    List<int>? AllowedPlantIds = null,
    int? PageNumber = null,
    int? PageSize = null,
    string? SearchTerm = null,
    IReadOnlyCollection<int>? AllowedBranchIds = null) : IRequest<List<DiePreparationDto>>;

public class GetAllDiePreparationsQueryHandler : IRequestHandler<GetAllDiePreparationsQuery, List<DiePreparationDto>>
{
    private const int DefaultMaxRows = 500;
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetAllDiePreparationsQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<List<DiePreparationDto>> Handle(GetAllDiePreparationsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.DiePreparation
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
            query = query.Where(d => EF.Functions.Like(d.PreparationNo, $"{term}%") ||
                                     (d.ProofReference != null && d.ProofReference.Contains(term)) ||
                                     (d.WorkDescription != null && d.WorkDescription.Contains(term)));
        }

        var orderedQuery = from d in query
                           join c in _context.Branch.AsNoTracking() on d.BranchId equals c.Id into compJoin
                           from c in compJoin.DefaultIfEmpty()
                           join p in _context.Plant.AsNoTracking() on d.PlantId equals p.Id into plantJoin
                           from p in plantJoin.DefaultIfEmpty()
                           join dm in _context.DieMaster.AsNoTracking() on d.DieId equals dm.Id into dmJoin
                           from dm in dmJoin.DefaultIfEmpty()
                           join u in _context.Users.AsNoTracking() on d.PreparedByUserId equals u.Id into uJoin
                           from u in uJoin.DefaultIfEmpty()
                           join s in _context.StatusMaster.AsNoTracking() on d.StatusId equals s.Id into sJoin
                           from s in sJoin.DefaultIfEmpty()
                           join pm in _context.ProfileMaster.AsNoTracking() on dm.ProfileId equals pm.Id into pmJoin
                           from pm in pmJoin.DefaultIfEmpty()
                           orderby d.CreatedOn descending
                           select new
                           {
                               Dto = new DiePreparationDto
                               {
                                   Id = d.Id,
                                   BranchId = d.BranchId,
                                   BranchName = c != null ? c.Name : string.Empty,
                                   PlantId = d.PlantId,
                                   PlantName = p != null ? p.PlantName : string.Empty,
                                   DieId = d.DieId,
                                   DieCode = dm != null ? dm.DieCode : string.Empty,
                                   DieName = dm != null ? dm.DieName : string.Empty,
                                   PreparationNo = d.PreparationNo,
                                   PreparedByUserId = d.PreparedByUserId,
                                   PreparedByUserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : string.Empty,
                                   WorkDescription = d.WorkDescription,
                                   StartDate = d.StartDate,
                                   EndDate = d.EndDate,
                                   PreparationType = d.PreparationType,
                                   ProofReference = d.ProofReference,
                                   BreakdownReason = d.BreakdownReason,
                                   DieType = !string.IsNullOrWhiteSpace(d.DieType) ? d.DieType : (dm != null ? dm.DieType : null),
                                   CavityCount = d.CavityCount > 0 ? d.CavityCount : (dm != null && dm.CavityCount > 0 ? dm.CavityCount : 1),
                                   HasReadyForTrial = d.HasReadyForTrial,
                                   IsBrokenDuringWashing = d.IsBrokenDuringWashing,
                                   BlueprintNo = pm != null ? pm.ProfileCode : null,
                                   StatusId = d.StatusId,
                                   StatusCode = s != null ? s.StatusCode : string.Empty,
                                   StatusName = s != null ? s.StatusName : string.Empty,
                                   IsActive = d.IsActive,
                                   CreatedOn = d.CreatedOn,
                                   UpdatedOn = d.UpdatedOn
                               },
                               ProfileId = dm != null ? dm.ProfileId : 0
                           };

        var pagedQuery = (request.PageNumber.HasValue && request.PageSize.HasValue && request.PageNumber > 0 && request.PageSize > 0)
            ? orderedQuery.Skip((request.PageNumber.Value - 1) * Math.Min(request.PageSize.Value, 200)).Take(Math.Min(request.PageSize.Value, 200))
            : orderedQuery.Take(DefaultMaxRows);

        var rows = await pagedQuery.ToListAsync(cancellationToken);
        if (rows.Count == 0)
            return new List<DiePreparationDto>();

        var proofRefs = rows.Where(r => !string.IsNullOrWhiteSpace(r.Dto.ProofReference)).Select(r => r.Dto.ProofReference!).Distinct().ToList();
        var dieIds = rows.Where(r => r.Dto.DieId > 0).Select(r => r.Dto.DieId).Distinct().ToList();
        var profileIds = rows.Where(r => r.ProfileId > 0).Select(r => r.ProfileId).Distinct().ToList();

        var blueprints = await _context.DieBluePrints.AsNoTracking()
            .Where(b => !b.IsDelete &&
                        (proofRefs.Contains(b.DevelopmentNo) ||
                         (b.DieId.HasValue && dieIds.Contains(b.DieId.Value)) ||
                         profileIds.Contains(b.ProfileId)))
            .OrderByDescending(b => b.Id)
            .Select(b => new { b.Id, b.DevelopmentNo, b.DieId, b.ProfileId, b.IsActive })
            .ToListAsync(cancellationToken);

        var caps = _guardService != null
            ? await _guardService.GetDiePreparationCapabilitiesAsync(rows.Select(r => r.Dto.Id).ToList(), cancellationToken)
            : new Dictionary<int, WorkflowCapability>();

        var visible = new List<DiePreparationDto>(rows.Count);
        foreach (var row in rows)
        {
            var bp = (!string.IsNullOrWhiteSpace(row.Dto.ProofReference)
                         ? blueprints.FirstOrDefault(b => b.DevelopmentNo == row.Dto.ProofReference)
                         : null)
                     ?? (row.Dto.DieId > 0 ? blueprints.FirstOrDefault(b => b.DieId == row.Dto.DieId) : null)
                     ?? (row.ProfileId > 0 ? blueprints.FirstOrDefault(b => b.ProfileId == row.ProfileId) : null);

            bool isStillPending = row.Dto.StatusCode is "PENDING" or "DRAFT";
            if (isStillPending && bp != null && !bp.IsActive)
                continue;

            if (bp != null)
            {
                if (string.IsNullOrWhiteSpace(row.Dto.ProofReference))
                    row.Dto.ProofReference = bp.DevelopmentNo;
                row.Dto.BlueprintNo = bp.DevelopmentNo;
            }
            if (caps.TryGetValue(row.Dto.Id, out var cap))
            {
                row.Dto.CanEdit = cap.CanEdit;
                row.Dto.CanDelete = cap.CanDelete;
                row.Dto.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
                row.Dto.ActionLockReason = cap.ActionLockReason;
            }
            visible.Add(row.Dto);
        }

        return visible;
    }
}
