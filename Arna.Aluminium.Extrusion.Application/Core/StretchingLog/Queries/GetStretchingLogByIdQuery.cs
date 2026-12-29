using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Queries;

public record GetStretchingLogByIdQuery(int Id) : IRequest<StretchingLogDto?>;

public class GetStretchingLogByIdQueryHandler : IRequestHandler<GetStretchingLogByIdQuery, StretchingLogDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetStretchingLogByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<StretchingLogDto?> Handle(GetStretchingLogByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from e in _context.StretchingLog.AsNoTracking()
                      where e.Id == request.Id && !e.IsDelete
                      join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                      join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                      join er in _context.ExtrusionRun.AsNoTracking() on e.ExtrusionRunId equals er.Id into erj from er in erj.DefaultIfEmpty()
                      join m in _context.Machine.AsNoTracking() on e.MachineId equals m.Id into mj from m in mj.DefaultIfEmpty()
                      join pop in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals pop.Id into popj from pop in popj.DefaultIfEmpty()
                      join pr in _context.ProcessMaster.AsNoTracking() on pop.ProcessId equals pr.Id into prj from pr in prj.DefaultIfEmpty()
                      join emp in _context.Users.AsNoTracking() on e.OperatorUserId equals emp.Id into empj from emp in empj.DefaultIfEmpty()
                      join cu in _context.Users.AsNoTracking() on e.ClaimedByUserId equals cu.Id into cuj from cu in cuj.DefaultIfEmpty()
                      select new StretchingLogDto
                      {
                          Id = e.Id,
                          BranchId = e.BranchId,
                          BranchName = c != null ? c.Name : string.Empty,
                          PlantId = e.PlantId,
                          PlantName = p != null ? p.PlantName : string.Empty,
                          ExtrusionRunId = e.ExtrusionRunId,
                          ExtrusionRunNo = er != null ? er.RunNo : string.Empty,
                          MachineId = e.MachineId,
                          MachineName = m != null ? m.MachineName : string.Empty,
                          ProductionOperationId = e.ProductionOperationId,
                          OperationSummary = pop != null && pr != null ? $"Seq #{pop.SequenceNo} - {pr.ProcessName}" : $"Op #{e.ProductionOperationId}",
                          OperatorUserId = e.OperatorUserId,
                          OperatorEmployeeName = emp != null ? (emp.FirstName + " " + (emp.LastName ?? "")).Trim() : string.Empty,
                          StartTime = e.StartTime,
                          EndTime = e.EndTime,
                          InputLengthMm = e.InputLengthMm,
                          OutputLengthMm = e.OutputLengthMm,
                          StretchPercent = e.StretchPercent,
                          InputWeight = e.InputWeight,
                          OutputWeight = e.OutputWeight,
                          IsFinalConfirmation = e.IsFinalConfirmation,
                          ClaimedByUserId = e.ClaimedByUserId,
                          ClaimedByUserName = cu != null ? (cu.FirstName + " " + (cu.LastName ?? "")).Trim() : null,
                          ClaimedAtUtc = e.ClaimedAtUtc,
                          RowVersion = e.RowVersion,
                          IsActive = e.IsActive,
                          CreatedOn = e.CreatedOn,
                          UpdatedOn = e.UpdatedOn
                      }).FirstOrDefaultAsync(cancellationToken);

        if (dto != null && _guardService != null)
        {
            var cap = await _guardService.GetStretchingLogCapabilityAsync(dto.Id, cancellationToken);
            dto.CanEdit = cap.CanEdit;
            dto.CanDelete = cap.CanDelete;
            dto.CanToggleActive = cap.CanToggleActive;
            dto.ActionLockReason = cap.ActionLockReason;
        }

        return dto;
    }
}
