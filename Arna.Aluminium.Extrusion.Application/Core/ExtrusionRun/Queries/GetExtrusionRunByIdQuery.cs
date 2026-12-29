using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Queries;

public record GetExtrusionRunByIdQuery(int Id) : IRequest<ExtrusionRunDto?>;

public class GetExtrusionRunByIdQueryHandler : IRequestHandler<GetExtrusionRunByIdQuery, ExtrusionRunDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetExtrusionRunByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<ExtrusionRunDto?> Handle(GetExtrusionRunByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from e in _context.ExtrusionRun.AsNoTracking()
                         where e.Id == request.Id && !e.IsDelete
                         join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                         join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                         join m in _context.Machine.AsNoTracking() on e.PressMachineId equals m.Id into mj from m in mj.DefaultIfEmpty()
                         join dm in _context.DieMaster.AsNoTracking() on e.DieId equals dm.Id into dmj from dm in dmj.DefaultIfEmpty()
                         join op in _context.Users.AsNoTracking() on e.OperatorUserId equals op.Id into opj from op in opj.DefaultIfEmpty()
                         join sup in _context.Users.AsNoTracking() on e.SupervisorUserId equals sup.Id into supj from sup in supj.DefaultIfEmpty()
                         join s in _context.StatusMaster.AsNoTracking() on e.StatusId equals s.Id into sj from s in sj.DefaultIfEmpty()
                         join pop in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals pop.Id into popj from pop in popj.DefaultIfEmpty()
                         join pr in _context.ProcessMaster.AsNoTracking() on pop.ProcessId equals pr.Id into prj from pr in prj.DefaultIfEmpty()
                         join cu in _context.Users.AsNoTracking() on e.ClaimedByUserId equals cu.Id into cuj from cu in cuj.DefaultIfEmpty()
                         select new ExtrusionRunDto
                         {
                             Id = e.Id,
                             BranchId = e.BranchId,
                             BranchName = c != null ? c.Name : string.Empty,
                             PlantId = e.PlantId,
                             PlantName = p != null ? p.PlantName : string.Empty,
                             RunNo = e.RunNo,
                             PressMachineId = e.PressMachineId,
                             PressMachineCode = m != null ? m.MachineCode : string.Empty,
                             PressMachineName = m != null ? m.MachineName : string.Empty,
                             DieId = e.DieId,
                             DieCode = dm != null ? dm.DieCode : string.Empty,
                             DieName = dm != null ? dm.DieName : string.Empty,
                             OperatorUserId = e.OperatorUserId,
                             OperatorUserName = op != null ? (op.FirstName + " " + op.LastName).Trim() : null,
                             SupervisorUserId = e.SupervisorUserId,
                             SupervisorUserName = sup != null ? (sup.FirstName + " " + sup.LastName).Trim() : null,
                             StatusId = e.StatusId,
                             StatusCode = s != null ? s.StatusCode : string.Empty,
                             StatusName = s != null ? s.StatusName : string.Empty,
                             ProductionOperationId = e.ProductionOperationId,
                             OperationSummary = pop != null && pr != null ? $"Seq #{pop.SequenceNo} - {pr.ProcessName}" : $"Op #{e.ProductionOperationId}",
                             PressBilletDiameter = e.PressBilletDiameter,
                             BilletLengthMm = e.BilletLengthMm,
                             PressExitTemperature = e.PressExitTemperature,
                             IsFinalConfirmation = e.IsFinalConfirmation,
                             ClaimedByUserId = e.ClaimedByUserId,
                             ClaimedByUserName = cu != null ? (cu.FirstName + " " + (cu.LastName ?? "")).Trim() : null,
                             ClaimedAtUtc = e.ClaimedAtUtc,
                             RowVersion = e.RowVersion,
                             IsActive = e.IsActive,
                             CreatedOn = e.CreatedOn,
                             UpdatedOn = e.UpdatedOn
                         }).FirstOrDefaultAsync(cancellationToken);

        if (dto == null) return null;

        dto.Items = await (from it in _context.ExtrusionRunItem.AsNoTracking()
                           where it.ExtrusionRunId == dto.Id && !it.IsDelete
                           join bhci in _context.BilletHeatingChargeItem.AsNoTracking() on it.BilletHeatingChargeItemId equals bhci.Id into bhcij from bhci in bhcij.DefaultIfEmpty()
                           join bhc in _context.BilletHeatingCharge.AsNoTracking() on bhci.BilletHeatingChargeId equals bhc.Id into bhcj from bhc in bhcj.DefaultIfEmpty()
                           join s in _context.StatusMaster.AsNoTracking() on it.StatusId equals s.Id into sj from s in sj.DefaultIfEmpty()
                           orderby it.SequenceNo
                           select new ExtrusionRunItemDto
                           {
                               Id = it.Id,
                               ExtrusionRunId = it.ExtrusionRunId,
                               BilletHeatingChargeItemId = it.BilletHeatingChargeItemId,
                               ChargeItemLabel = bhc != null && bhci != null ? $"{bhc.ChargeNo} ({bhci.NoOfBillets} billets)" : $"ChargeItem #{it.BilletHeatingChargeItemId}",
                               SequenceNo = it.SequenceNo,
                               InputWeight = it.InputWeight,
                               OutputWeight = it.OutputWeight,
                               ButtScrapWeight = it.ButtScrapWeight,
                               StatusId = it.StatusId,
                               StatusCode = s != null ? s.StatusCode : string.Empty,
                               StatusName = s != null ? s.StatusName : string.Empty,
                               StartTime = it.StartTime,
                               EndTime = it.EndTime,
                               Remarks = it.Remarks,
                               IsActive = it.IsActive
                           }).ToListAsync(cancellationToken);

        dto.Parameters = await (from prm in _context.ExtrusionRunParameter.AsNoTracking()
                                where prm.ExtrusionRunId == dto.Id && !prm.IsDelete
                                join uom in _context.Uom.AsNoTracking() on prm.UomId equals uom.Id into uomj from uom in uomj.DefaultIfEmpty()
                                join u in _context.Users.AsNoTracking() on prm.RecordedByUserId equals u.Id into uj from u in uj.DefaultIfEmpty()
                                select new ExtrusionRunParameterDto
                                {
                                    Id = prm.Id,
                                    BranchId = prm.BranchId,
                                    PlantId = prm.PlantId,
                                    ExtrusionRunId = prm.ExtrusionRunId,
                                    UomId = prm.UomId,
                                    UomCode = uom != null ? uom.UomCode : string.Empty,
                                    ParameterCode = prm.ParameterCode,
                                    TargetValue = prm.TargetValue,
                                    ActualValue = prm.ActualValue,
                                    RecordedOn = prm.RecordedOn,
                                    RecordedByUserId = prm.RecordedByUserId,
                                    RecordedByUserName = u != null ? (u.FirstName + " " + u.LastName).Trim() : null,
                                    IsActive = prm.IsActive
                                }).ToListAsync(cancellationToken);

        if (_guardService != null)
        {
            var cap = await _guardService.GetExtrusionRunCapabilityAsync(dto.Id, cancellationToken);
            dto.CanEdit = cap.CanEdit;
            dto.CanDelete = cap.CanDelete;
            dto.CanToggleActive = cap.CanToggleActive;
            dto.ActionLockReason = cap.ActionLockReason;
        }

        return dto;
    }
}
