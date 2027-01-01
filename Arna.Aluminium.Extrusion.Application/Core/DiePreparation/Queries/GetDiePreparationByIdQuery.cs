using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Queries;

public record GetDiePreparationByIdQuery(int Id) : IRequest<DiePreparationDto?>;

public class GetDiePreparationByIdQueryHandler : IRequestHandler<GetDiePreparationByIdQuery, DiePreparationDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetDiePreparationByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<DiePreparationDto?> Handle(GetDiePreparationByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await (from d in _context.DiePreparation.AsNoTracking()
                          where d.Id == request.Id && !d.IsDelete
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
                          let bp = _context.DieBluePrints.AsNoTracking()
                              .Where(b => !b.IsDelete && (
                                  (!string.IsNullOrEmpty(d.ProofReference) && b.DevelopmentNo == d.ProofReference) ||
                                  (d.DieId > 0 && b.DieId == d.DieId) ||
                                  (dm != null && dm.ProfileId > 0 && b.ProfileId == dm.ProfileId)))
                              .OrderByDescending(b => !string.IsNullOrEmpty(d.ProofReference) && b.DevelopmentNo == d.ProofReference ? 3 : (d.DieId > 0 && b.DieId == d.DieId ? 2 : 1))
                              .ThenByDescending(b => b.Id)
                              .FirstOrDefault()
                          select new DiePreparationDto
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
                              ProofReference = !string.IsNullOrWhiteSpace(d.ProofReference) ? d.ProofReference : (bp != null ? bp.DevelopmentNo : null),
                              BreakdownReason = d.BreakdownReason,
                              DieType = !string.IsNullOrWhiteSpace(d.DieType) ? d.DieType : (dm != null ? dm.DieType : null),
                              CavityCount = d.CavityCount > 0 ? d.CavityCount : (dm != null && dm.CavityCount > 0 ? dm.CavityCount : 1),
                              HasReadyForTrial = d.HasReadyForTrial,
                              IsBrokenDuringWashing = d.IsBrokenDuringWashing,
                              BlueprintImage = bp != null && !string.IsNullOrWhiteSpace(bp.DieBluePrintsImage)
                                  ? bp.DieBluePrintsImage
                                  : (pm != null ? pm.DrawingImage : null),
                              BlueprintDocument = bp != null ? bp.DieBluePrintsDocument : null,
                              BlueprintNo = bp != null ? bp.DevelopmentNo : (pm != null ? pm.ProfileCode : null),
                              StatusId = d.StatusId,
                              StatusCode = s != null ? s.StatusCode : string.Empty,
                              StatusName = s != null ? s.StatusName : string.Empty,
                              IsActive = d.IsActive,
                              CreatedOn = d.CreatedOn,
                              UpdatedOn = d.UpdatedOn
                          }).FirstOrDefaultAsync(cancellationToken);

        if (item != null && _guardService != null)
        {
            var cap = await _guardService.GetDiePreparationCapabilityAsync(item.Id, cancellationToken);
            item.CanEdit = cap.CanEdit;
            item.CanDelete = cap.CanDelete;
            item.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
            item.ActionLockReason = cap.ActionLockReason;
        }

        return item;
    }
}
