using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.JobCard.Commands;

public record UpdateJobCardCommand(UpdateJobCardDto Dto) : IRequest<Result>;

public class UpdateJobCardCommandHandler : IRequestHandler<UpdateJobCardCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider? _dateTime;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;
    public UpdateJobCardCommandHandler(IApplicationDbContext context, IDateTimeProvider? dateTime = null, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _dateTime = dateTime;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateJobCardCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        try
        {
            return await _context.ExecuteInTransactionAsync(async ct =>
            {
                var entity = await _context.JobCard.FirstOrDefaultAsync(e => e.Id == dto.Id && e.BranchId == dto.BranchId && e.PlantId == dto.PlantId && !e.IsDelete, ct);
                if (entity == null) return Result.Failure("Job Card not found.");

                if (_guardService != null)
                {
                    var cap = await _guardService.GetJobCardCapabilityAsync(entity.Id, ct);
                    if (!cap.CanEdit)
                        return Result.Failure(cap.ActionLockReason ?? $"Cannot edit Job Card '{entity.JobCardNo}'.");
                }

                var currentStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.Id == entity.StatusId)
                    .Select(s => s.StatusCode)
                    .FirstOrDefaultAsync(ct);
                if (currentStatus == "COMPLETED" || currentStatus == "CANCELLED")
                    return Result.Failure($"Cannot edit Job Card '{entity.JobCardNo}' because its status is {currentStatus}.");

                bool heatingStarted = await StageAutoGenerationHelper.IsHeatingActuallyStartedAsync(_context, entity.ProductionOrderId, ct);
                if (heatingStarted)
                    return Result.Failure($"Cannot edit Job Card '{entity.JobCardNo}' because Billet Heating has already started for this Production Order.");

                string jobCardNumber = dto.JobCardNo.Trim().ToUpper();
                bool exists = await _context.JobCard.AsNoTracking().AnyAsync(j => j.BranchId == dto.BranchId && j.JobCardNo.ToUpper() == jobCardNumber && j.Id != dto.Id && !j.IsDelete, ct);
                if (exists) return Result.Failure($"Job Card '{jobCardNumber}' already exists.");

                if (dto.Operations.GroupBy(o => o.ProductionOperationId).Any(g => g.Count() > 1))
                    return Result.Failure("Duplicate operations cannot be added to the same Job Card.");

                var validator = new JobCardEligibility(_context, dto.BranchId, dto.PlantId, dto.ProductionOrderId);
                var eligibility = await validator.ValidateAsync(dto.StatusId, dto.IsActive, isStartingWork: currentStatus == "DRAFT",
                    dto.Operations.Select(operation => operation.ProductionOperationId), dto.Workers, ct);
                if (!eligibility.IsSuccess)
                    return Result.Failure(eligibility.Message, eligibility.ErrorCode);
                _context.SetRowVersionOriginalValue(entity, dto.RowVersion);

                int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
                var now = _dateTime?.UtcNow ?? DateTime.UtcNow;

                entity.BranchId = dto.BranchId;
                entity.PlantId = dto.PlantId;
                entity.ProductionOrderId = dto.ProductionOrderId;
                entity.JobCardNo = jobCardNumber;
                entity.AssignedUserId = dto.AssignedUserId > 0 ? dto.AssignedUserId : null;
                entity.SupervisorUserId = dto.SupervisorUserId > 0 ? dto.SupervisorUserId : null;
                entity.TeamHeadUserId = dto.TeamHeadUserId > 0 ? dto.TeamHeadUserId : null;
                entity.StatusId = dto.StatusId;
                entity.IsActive = dto.IsActive;
                entity.UpdatedBy = userId;
                entity.UpdatedOn = now;

                var existingOps = await _context.JobCardOperation.Where(o => o.JobCardId == entity.Id && !o.IsDelete).ToListAsync(ct);
                foreach (var ex in existingOps)
                {
                    ex.IsDelete = true;
                    ex.IsActive = false;
                    ex.UpdatedBy = userId;
                    ex.UpdatedOn = now;
                }

                foreach (var op in dto.Operations.Where(o => o.ProductionOperationId > 0))
                {
                    _context.JobCardOperation.Add(new JobCardOperation
                    {
                        JobCardId = entity.Id,
                        ProductionOperationId = op.ProductionOperationId,
                        StatusId = op.StatusId > 0 ? op.StatusId : entity.StatusId,
                        IsActive = op.IsActive,
                        IsDelete = false,
                        CreatedBy = userId,
                        CreatedOn = now,
                        UpdatedBy = userId,
                        UpdatedOn = now
                    });
                }

                var existingWorkers = await _context.JobCardWorker.Where(w => w.JobCardId == entity.Id && !w.IsDelete).ToListAsync(ct);
                foreach (var ex in existingWorkers)
                {
                    ex.IsDelete = true;
                    ex.IsActive = false;
                    ex.UpdatedBy = userId;
                    ex.UpdatedOn = now;
                }

                foreach (var wk in dto.Workers.Where(w => w.UserId > 0).GroupBy(w => new { w.UserId, w.ProductionOperationId }).Select(g => g.First()))
                {
                    _context.JobCardWorker.Add(new JobCardWorker
                    {
                        BranchId = entity.BranchId,
                        PlantId = entity.PlantId,
                        JobCardId = entity.Id,
                        ProductionOperationId = wk.ProductionOperationId > 0 ? wk.ProductionOperationId : null,
                        UserId = wk.UserId,
                        RoleType = string.IsNullOrWhiteSpace(wk.RoleType) ? "WORKER" : wk.RoleType.Trim(),
                        AssignedByUserId = wk.AssignedByUserId > 0 ? wk.AssignedByUserId : (entity.TeamHeadUserId ?? userId),
                        AllocatedQuantity = wk.AllocatedQuantity is > 0m ? wk.AllocatedQuantity.Value : null,
                        IsActive = wk.IsActive,
                        IsDelete = false,
                        CreatedBy = userId,
                        CreatedOn = now,
                        UpdatedBy = userId,
                        UpdatedOn = now
                    });
                }

                await _context.SaveChangesAsync(ct);
                await StageAutoGenerationHelper.CascadeFromJobCardAsync(_context, entity.Id, entity.ProductionOrderId, entity.IsActive, false, userId, ct);

                if (!entity.IsActive)
                    return Result.Success("Job Card updated to Inactive; pending Billet Heating items have been hidden.");

                if (eligibility.Data is "ASSIGNED" or "IN_PROGRESS" or "COMPLETED")
                {
                    var autoRes = await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(_context, entity.ProductionOrderId, userId, ct, _docNoGenerator);
                    return Result.Success(autoRes.Message);
                }

                return Result.Success("Job Card updated successfully.");
            }, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("This Job Card was modified by another user. Please refresh and try again.");
        }
    }
}
