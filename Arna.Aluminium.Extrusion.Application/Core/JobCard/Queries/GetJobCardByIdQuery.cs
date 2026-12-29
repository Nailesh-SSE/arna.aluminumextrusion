using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.JobCard.Queries;

public record GetJobCardByIdQuery(int Id) : IRequest<JobCardDto?>;

public class GetJobCardByIdQueryHandler : IRequestHandler<GetJobCardByIdQuery, JobCardDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetJobCardByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<JobCardDto?> Handle(GetJobCardByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from e in _context.JobCard.AsNoTracking()
                         where e.Id == request.Id && !e.IsDelete
                         join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                         join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                         join po in _context.ProductionOrder.AsNoTracking() on e.ProductionOrderId equals po.Id into poj from po in poj.DefaultIfEmpty()
                         join u in _context.Users.AsNoTracking() on e.AssignedUserId equals u.Id into uj from u in uj.DefaultIfEmpty()
                         join sup in _context.Users.AsNoTracking() on e.SupervisorUserId equals sup.Id into supj from sup in supj.DefaultIfEmpty()
                         join th in _context.Users.AsNoTracking() on e.TeamHeadUserId equals th.Id into thj from th in thj.DefaultIfEmpty()
                         join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sj from s in sj.DefaultIfEmpty()
                         select new JobCardDto
                         {
                             Id = e.Id,
                             BranchId = e.BranchId,
                             BranchName = c != null ? c.Name : string.Empty,
                             PlantId = e.PlantId,
                             PlantName = p != null ? p.PlantName : string.Empty,
                             ProductionOrderId = e.ProductionOrderId,
                             ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                             JobCardNo = e.JobCardNo,
                             AssignedUserId = e.AssignedUserId,
                             AssignedUserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : null,
                             SupervisorUserId = e.SupervisorUserId,
                             SupervisorUserName = sup != null ? (sup.FirstName + " " + sup.LastName).Trim() : null,
                             TeamHeadUserId = e.TeamHeadUserId,
                             TeamHeadUserName = th != null ? (th.FirstName + " " + th.LastName).Trim() : null,
                             StatusId = e.StatusId,
                             StatusCode = s != null ? s.StatusCode : string.Empty,
                             StatusName = s != null ? s.StatusName : string.Empty,
                             PlannedStart = null,
                             PlannedEnd = null,
                             ActualStart = null,
                             ActualEnd = null,
                             IsActive = e.IsActive,
                             RowVersion = e.RowVersion,
                             CreatedOn = e.CreatedOn,
                             UpdatedOn = e.UpdatedOn
                         }).FirstOrDefaultAsync(cancellationToken);

        if (dto == null) return null;

        dto.Operations = await (from jco in _context.JobCardOperation.AsNoTracking()
                                where jco.JobCardId == dto.Id && !jco.IsDelete
                                join op in _context.ProductionOperation.AsNoTracking() on jco.ProductionOperationId equals op.Id into opj from op in opj.DefaultIfEmpty()
                                join pr in _context.ProcessMaster.AsNoTracking() on op.ProcessId equals pr.Id into prj from pr in prj.DefaultIfEmpty()
                                join s in _context.StatusMaster.AsNoTracking() on jco.StatusId equals s.Id into sj from s in sj.DefaultIfEmpty()
                                select new JobCardOperationDto
                                {
                                    Id = jco.Id,
                                    JobCardId = jco.JobCardId,
                                    ProductionOperationId = jco.ProductionOperationId,
                                    SequenceNo = op != null ? op.SequenceNo : 0,
                                    ProcessName = pr != null ? pr.ProcessName : string.Empty,
                                    OperationSummary = op != null && pr != null ? $"Seq #{op.SequenceNo} - {pr.ProcessName}" : $"Op #{jco.ProductionOperationId}",
                                    StatusId = jco.StatusId,
                                    StatusCode = s != null ? s.StatusCode : string.Empty,
                                    StatusName = s != null ? s.StatusName : string.Empty,
                                    IsActive = jco.IsActive
                                }).ToListAsync(cancellationToken);

        var opIds = dto.Operations.Select(o => o.ProductionOperationId).Distinct().ToList();
        if (opIds.Count > 0)
        {
            var opDates = await _context.ProductionOperation.AsNoTracking()
                .Where(op => opIds.Contains(op.Id) && !op.IsDelete)
                .Select(op => new { op.PlannedStart, op.PlannedEnd, op.ActualStart, op.ActualEnd })
                .ToListAsync(cancellationToken);

            dto.PlannedStart = opDates.Where(o => o.PlannedStart.HasValue).Select(o => o.PlannedStart).Min();
            dto.PlannedEnd = opDates.Where(o => o.PlannedEnd.HasValue).Select(o => o.PlannedEnd).Max();
            dto.ActualStart = opDates.Where(o => o.ActualStart.HasValue).Select(o => o.ActualStart).Min();
            dto.ActualEnd = opDates.Count > 0 && opDates.All(o => o.ActualEnd.HasValue)
                ? opDates.Select(o => o.ActualEnd).Max()
                : null;
        }

        dto.Workers = await (from w in _context.JobCardWorker.AsNoTracking()
                             where w.JobCardId == dto.Id && !w.IsDelete
                             join u in _context.Users.AsNoTracking() on w.UserId equals u.Id into uj from u in uj.DefaultIfEmpty()
                             join ab in _context.Users.AsNoTracking() on w.AssignedByUserId equals ab.Id into abj from ab in abj.DefaultIfEmpty()
                             join op in _context.ProductionOperation.AsNoTracking() on w.ProductionOperationId equals op.Id into opj from op in opj.DefaultIfEmpty()
                             join pr in _context.ProcessMaster.AsNoTracking() on op.ProcessId equals pr.Id into prj from pr in prj.DefaultIfEmpty()
                             select new JobCardWorkerDto
                             {
                                 Id = w.Id,
                                 JobCardId = w.JobCardId,
                                 ProductionOperationId = w.ProductionOperationId,
                                 OperationSummary = op != null ? $"Seq #{op.SequenceNo} - {(pr != null ? pr.ProcessName : "")}" : null,
                                 UserId = w.UserId,
                                 UserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : string.Empty,
                                 RoleType = w.RoleType,
                                 AssignedByUserId = w.AssignedByUserId,
                                 AssignedByUserName = ab != null ? (ab.FirstName + " " + ab.LastName).Trim() : null,
                                 AllocatedQuantity = w.AllocatedQuantity,
                                 IsActive = w.IsActive
                             }).ToListAsync(cancellationToken);

        if (_guardService != null)
        {
            var cap = await _guardService.GetJobCardCapabilityAsync(dto.Id, cancellationToken);
            dto.CanEdit = cap.CanEdit;
            dto.CanDelete = cap.CanDelete;
            dto.CanToggleActive = cap.CanToggleActive;
            dto.ActionLockReason = cap.ActionLockReason;
        }

        return dto;
    }
}
