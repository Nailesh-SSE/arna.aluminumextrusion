using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;

public record GetProductionOperationByIdQuery(int Id) : IRequest<ProductionOperationDto?>;

public class GetProductionOperationByIdQueryHandler : IRequestHandler<GetProductionOperationByIdQuery, ProductionOperationDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetProductionOperationByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<ProductionOperationDto?> Handle(GetProductionOperationByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from e in _context.ProductionOperation.AsNoTracking()
                         where e.Id == request.Id && !e.IsDelete
                         join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                         join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                         join poi in _context.ProductionOrderItem.AsNoTracking() on e.ProductionOrderItemId equals poi.Id into poij from poi in poij.DefaultIfEmpty()
                         join po in _context.ProductionOrder.AsNoTracking() on poi.ProductionOrderId equals po.Id into poj from po in poj.DefaultIfEmpty()
                         join itm in _context.ItemMaster.AsNoTracking() on poi.ItemId equals itm.Id into itmj from itm in itmj.DefaultIfEmpty()
                         join pr in _context.ProcessMaster.AsNoTracking() on e.ProcessId equals pr.Id into prj from pr in prj.DefaultIfEmpty()
                         join m in _context.Machine.AsNoTracking() on e.MachineId equals m.Id into mj from m in mj.DefaultIfEmpty()
                         join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sj from s in sj.DefaultIfEmpty()
                         select new ProductionOperationDto
                         {
                             Id = e.Id,
                             BranchId = e.BranchId,
                             BranchName = c != null ? c.Name : string.Empty,
                             PlantId = e.PlantId,
                             PlantName = p != null ? p.PlantName : string.Empty,
                             ProductionOrderItemId = e.ProductionOrderItemId,
                             ProductionOrderId = po != null ? po.Id : 0,
                             ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                             LineNo = poi != null ? poi.LineNo : 0,
                             ItemCode = itm != null ? itm.ItemCode : string.Empty,
                             ItemName = itm != null ? itm.ItemName : string.Empty,
                             ProcessRouteStepId = e.ProcessRouteStepId,
                             SequenceNo = e.SequenceNo,
                             ProcessId = e.ProcessId,
                             ProcessCode = pr != null ? pr.ProcessCode : string.Empty,
                             ProcessName = pr != null ? pr.ProcessName : string.Empty,
                             MachineId = e.MachineId,
                             MachineCode = m != null ? m.MachineCode : null,
                             MachineName = m != null ? m.MachineName : null,
                             StatusId = e.StatusId,
                             StatusCode = s != null ? s.StatusCode : string.Empty,
                             StatusName = s != null ? s.StatusName : string.Empty,
                             PlannedStart = e.PlannedStart,
                             PlannedEnd = e.PlannedEnd,
                             ActualStart = e.ActualStart,
                             ActualEnd = e.ActualEnd,
                             ScheduleStatus = e.ScheduleStatus,
                             VarianceMinutes = e.VarianceMinutes,
                             StartScheduleStatus = e.StartScheduleStatus,
                             FinishScheduleStatus = e.FinishScheduleStatus,
                             StartVarianceMinutes = e.StartVarianceMinutes,
                             FinishVarianceMinutes = e.FinishVarianceMinutes,
                             IsActive = e.IsActive,
                             CreatedOn = e.CreatedOn,
                             UpdatedOn = e.UpdatedOn
                         }).FirstOrDefaultAsync(cancellationToken);

        if (dto == null) return null;

        dto.Operators = await (from op in _context.ProductionOperationOperator.AsNoTracking()
                               where op.ProductionOperationId == dto.Id && !op.IsDelete
                               join u in _context.Users.AsNoTracking() on op.UserId equals u.Id into uj from u in uj.DefaultIfEmpty()
                               select new ProductionOperationOperatorDto
                               {
                                   Id = op.Id,
                                   BranchId = op.BranchId,
                                   PlantId = op.PlantId,
                                   ProductionOperationId = op.ProductionOperationId,
                                   UserId = op.UserId,
                                   UserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : string.Empty,
                                   RoleType = op.RoleType,
                                   StartTime = op.StartTime,
                                   EndTime = op.EndTime,
                                   IsActive = op.IsActive
                               }).ToListAsync(cancellationToken);

        if (_guardService != null)
        {
            var cap = await _guardService.GetProductionOperationCapabilityAsync(dto.Id, cancellationToken);
            dto.CanEdit = cap.CanEdit;
            dto.CanDelete = cap.CanDelete;
            dto.CanToggleActive = cap.CanToggleActive;
            dto.ActionLockReason = cap.ActionLockReason;
        }

        return dto;
    }
}
