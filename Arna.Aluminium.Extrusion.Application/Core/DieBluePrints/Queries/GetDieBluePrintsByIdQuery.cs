using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Queries;

public record GetDieBluePrintsByIdQuery(int Id) : IRequest<DieBluePrintsDto?>;

public class GetDieBluePrintsByIdQueryHandler : IRequestHandler<GetDieBluePrintsByIdQuery, DieBluePrintsDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;

    public GetDieBluePrintsByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<DieBluePrintsDto?> Handle(GetDieBluePrintsByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await (from d in _context.DieBluePrints.AsNoTracking()
                          where d.Id == request.Id && !d.IsDelete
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
                          }).FirstOrDefaultAsync(cancellationToken);

        if (item != null && _guardService != null)
        {
            var cap = await _guardService.GetDieBluePrintsCapabilityAsync(item.Id, cancellationToken);
            item.CanEdit = cap.CanEdit;
            item.CanDelete = cap.CanDelete;
            item.CanToggleActive = cap.CanEdit && cap.CanToggleActive;
            item.ActionLockReason = cap.ActionLockReason;
        }

        return item;
    }
}
