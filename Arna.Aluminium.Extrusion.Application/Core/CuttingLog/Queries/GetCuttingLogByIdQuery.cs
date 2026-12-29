using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Queries;

public record GetCuttingLogByIdQuery(int Id) : IRequest<CuttingLogDto?>;

public class GetCuttingLogByIdQueryHandler : IRequestHandler<GetCuttingLogByIdQuery, CuttingLogDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    public GetCuttingLogByIdQueryHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null)
    {
        _context = context;
        _guardService = guardService;
    }

    public async Task<CuttingLogDto?> Handle(GetCuttingLogByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await (from e in _context.CuttingLog.AsNoTracking()
                         where e.Id == request.Id && !e.IsDelete
                         join c in _context.Branch.AsNoTracking() on e.BranchId equals c.Id into cj from c in cj.DefaultIfEmpty()
                         join p in _context.Plant.AsNoTracking() on e.PlantId equals p.Id into pj from p in pj.DefaultIfEmpty()
                         join pop in _context.ProductionOperation.AsNoTracking() on e.ProductionOperationId equals pop.Id into popj from pop in popj.DefaultIfEmpty()
                         join pr in _context.ProcessMaster.AsNoTracking() on pop.ProcessId equals pr.Id into prj from pr in prj.DefaultIfEmpty()
                         join m in _context.Machine.AsNoTracking() on e.MachineId equals m.Id into mj from m in mj.DefaultIfEmpty()
                         join u in _context.Users.AsNoTracking() on e.OperatorUserId equals u.Id into uj from u in uj.DefaultIfEmpty()
                         join cu in _context.Users.AsNoTracking() on e.ClaimedByUserId equals cu.Id into cuj from cu in cuj.DefaultIfEmpty()
                         select new CuttingLogDto
                         {
                             Id = e.Id,
                             BranchId = e.BranchId,
                             BranchName = c != null ? c.Name : string.Empty,
                             PlantId = e.PlantId,
                             PlantName = p != null ? p.PlantName : string.Empty,
                             ProductionOperationId = e.ProductionOperationId,
                             OperationSummary = pop != null && pr != null ? $"Seq #{pop.SequenceNo} - {pr.ProcessName}" : $"Op #{e.ProductionOperationId}",
                             MachineId = e.MachineId,
                             MachineName = m != null ? m.MachineName : string.Empty,
                             OperatorUserId = e.OperatorUserId,
                             OperatorUserName = u != null ? (u.FirstName + " " + (u.LastName ?? "")).Trim() : null,
                             StartTime = e.StartTime,
                             EndTime = e.EndTime,
                             RequiredLengthMm = e.RequiredLengthMm,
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

        dto.Items = await (from it in _context.CuttingLogItem.AsNoTracking()
                           where it.CuttingLogId == dto.Id && !it.IsDelete
                           join pb in _context.ProductionBatch.AsNoTracking() on it.ProductionBatchId equals pb.Id into pbj from pb in pbj.DefaultIfEmpty()
                           select new CuttingLogItemDto
                           {
                               Id = it.Id,
                               BranchId = it.BranchId,
                               PlantId = it.PlantId,
                               CuttingLogId = it.CuttingLogId,
                               ProductionBatchId = it.ProductionBatchId,
                               BatchNo = pb != null ? pb.BatchNo : string.Empty,
                               InputWeight = it.InputWeight,
                               OutputLengthMm = it.OutputLengthMm,
                               OutputWeight = it.OutputWeight,
                               NoOfPieces = it.NoOfPieces,
                               Remarks = it.Remarks,
                               IsActive = it.IsActive
                           }).ToListAsync(cancellationToken);

        if (_guardService != null)
        {
            var cap = await _guardService.GetCuttingLogCapabilityAsync(dto.Id, cancellationToken);
            dto.CanEdit = cap.CanEdit;
            dto.CanDelete = cap.CanDelete;
            dto.CanToggleActive = cap.CanToggleActive;
            dto.ActionLockReason = cap.ActionLockReason;
        }

        return dto;
    }
}
