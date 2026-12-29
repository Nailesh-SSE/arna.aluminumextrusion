using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Queries;

public record GetBilletHeatingChargeByIdQuery(int Id) : IRequest<BilletHeatingChargeDto?>;

public class GetBilletHeatingChargeByIdQueryHandler : IRequestHandler<GetBilletHeatingChargeByIdQuery, BilletHeatingChargeDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetBilletHeatingChargeByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<BilletHeatingChargeDto?> Handle(GetBilletHeatingChargeByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from e in _context.BilletHeatingCharge.AsNoTracking()
                         where e.Id == request.Id && !e.IsDelete
                         join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                         join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                         join po in _context.ProductionOrder.AsNoTracking() on e.ProductionOrderId equals po.Id into poj from po in poj.DefaultIfEmpty()
                         join mi in _context.MaterialIssue.AsNoTracking() on e.MaterialIssueId equals mi.Id into mij from mi in mij.DefaultIfEmpty()
                         join fm in _context.Machine.AsNoTracking() on e.FurnaceMachineId equals fm.Id into fmj from fm in fmj.DefaultIfEmpty()
                         join sup in _context.Users.AsNoTracking() on e.SupervisorUserId equals sup.Id into supj from sup in supj.DefaultIfEmpty()
                         join op in _context.Users.AsNoTracking() on e.OperatorUserId equals op.Id into opj from op in opj.DefaultIfEmpty()
                         join uom in _context.Uom.AsNoTracking() on e.ChargeWeightUomId equals uom.Id into uomj from uom in uomj.DefaultIfEmpty()
                         join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sj from s in sj.DefaultIfEmpty()
                         join cu in _context.Users.AsNoTracking() on e.ClaimedByUserId equals cu.Id into cuj from cu in cuj.DefaultIfEmpty()
                         select new BilletHeatingChargeDto
                         {
                             Id = e.Id,
                             BranchId = e.BranchId,
                             BranchName = c != null ? c.Name : string.Empty,
                             PlantId = e.PlantId,
                             PlantName = p != null ? p.PlantName : string.Empty,
                             ChargeNo = e.ChargeNo,
                             ProductionOrderId = e.ProductionOrderId,
                             ProductionOrderNo = po != null ? po.ProductionOrderNo : string.Empty,
                             ProductionOperationId = e.ProductionOperationId,
                             MaterialIssueId = e.MaterialIssueId,
                             MaterialIssueNo = mi != null ? mi.IssueNo : string.Empty,
                             FurnaceMachineId = e.FurnaceMachineId,
                             FurnaceMachineCode = fm != null ? fm.MachineCode : string.Empty,
                             FurnaceMachineName = fm != null ? fm.MachineName : string.Empty,
                             SupervisorUserId = e.SupervisorUserId,
                             SupervisorUserName = sup != null ? (sup.FirstName + " " + sup.LastName).Trim() : null,
                             OperatorUserId = e.OperatorUserId,
                             OperatorUserName = op != null ? (op.FirstName + " " + op.LastName).Trim() : string.Empty,
                             TargetTemperature = e.TargetTemperature,
                             ActualTemperature = e.ActualTemperature,
                             TargetSoakTimeMinutes = e.TargetSoakTimeMinutes,
                             ActualSoakTimeMinutes = e.ActualSoakTimeMinutes,
                             StartTime = e.StartTime,
                             EndTime = e.EndTime,
                             ChargeWeight = e.ChargeWeight,
                             ChargeWeightUomId = e.ChargeWeightUomId,
                             ChargeWeightUomCode = uom != null ? uom.UomCode : string.Empty,
                             StatusId = e.StatusId,
                             StatusCode = s != null ? s.StatusCode : string.Empty,
                             StatusName = s != null ? s.StatusName : string.Empty,
                             IsFinalConfirmation = e.IsFinalConfirmation,
                             Remarks = e.Remarks,
                             ClaimedByUserId = e.ClaimedByUserId,
                             ClaimedByUserName = cu != null ? (cu.FirstName + " " + (cu.LastName ?? "")).Trim() : null,
                             ClaimedAtUtc = e.ClaimedAtUtc,
                             RowVersion = e.RowVersion,
                             IsActive = e.IsActive,
                             CreatedOn = e.CreatedOn,
                             UpdatedOn = e.UpdatedOn
                         }).FirstOrDefaultAsync(cancellationToken);

        if (dto == null) return null;

        dto.Items = await (from it in _context.BilletHeatingChargeItem.AsNoTracking()
                           where it.BilletHeatingChargeId == dto.Id && !it.IsDelete
                           join lot in _context.RawMaterialLot.AsNoTracking() on it.RawMaterialLotId equals lot.Id into lotj from lot in lotj.DefaultIfEmpty()
                           join au in _context.Uom.AsNoTracking() on it.AllocatedUomId equals au.Id into auj from au in auj.DefaultIfEmpty()
                           join hu in _context.Uom.AsNoTracking() on it.HeatedUomId equals hu.Id into huj from hu in huj.DefaultIfEmpty()
                           select new BilletHeatingChargeItemDto
                           {
                               Id = it.Id,
                               BilletHeatingChargeId = it.BilletHeatingChargeId,
                               MaterialIssueItemId = it.MaterialIssueItemId,
                               RawMaterialLotId = it.RawMaterialLotId,
                               LotNumber = lot != null ? lot.LotNumber : string.Empty,
                               AllocatedQuantity = it.AllocatedQuantity,
                               AllocatedUomId = it.AllocatedUomId,
                               AllocatedUomCode = au != null ? au.UomCode : string.Empty,
                               HeatedQuantity = it.HeatedQuantity,
                               HeatedUomId = it.HeatedUomId,
                               HeatedUomCode = hu != null ? hu.UomCode : string.Empty,
                               NoOfBillets = it.NoOfBillets,
                               BilletDiameter = it.BilletDiameter,
                               BilletLength = it.BilletLength,
                               Remarks = it.Remarks,
                               IsActive = it.IsActive
                           }).ToListAsync(cancellationToken);

        if (_guardService != null)
        {
            var cap = await _guardService.GetBilletHeatingCapabilityAsync(dto.Id, cancellationToken);
            dto.CanEdit = cap.CanEdit;
            dto.CanDelete = cap.CanDelete;
            dto.CanToggleActive = cap.CanToggleActive;
            dto.ActionLockReason = cap.ActionLockReason;
        }

        return dto;
    }
}
