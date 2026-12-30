using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.JobCard.Commands;

public record CreateJobCardCommand(CreateJobCardDto Dto) : IRequest<Result<int>>;

public class CreateJobCardCommandHandler : IRequestHandler<CreateJobCardCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider? _dateTime;
    private readonly IDocumentNumberGenerator? _docNoGenerator;
    public CreateJobCardCommandHandler(IApplicationDbContext context, IDateTimeProvider? dateTime = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _dateTime = dateTime;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateJobCardCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ProductionOrderId <= 0 || string.IsNullOrWhiteSpace(dto.JobCardNo) || dto.StatusId <= 0)
            return Result<int>.Failure("Branch, Plant, Production Order, Job Card Number, and Status are required.");

        string jobCardNumber = dto.JobCardNo.Trim().ToUpper();
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            bool exists = await _context.JobCard.AsNoTracking().AnyAsync(j => j.BranchId == dto.BranchId && j.JobCardNo.ToUpper() == jobCardNumber && !j.IsDelete, ct);
            if (exists) return Result<int>.Failure($"Job Card '{jobCardNumber}' already exists.");

            if (dto.Operations.GroupBy(o => o.ProductionOperationId).Any(g => g.Count() > 1))
                return Result<int>.Failure("Duplicate operations cannot be added to the same Job Card.");

            var validator = new JobCardEligibility(_context, dto.BranchId, dto.PlantId, dto.ProductionOrderId);
            var eligibility = await validator.ValidateAsync(dto.StatusId, dto.IsActive, isStartingWork: true,
                dto.Operations.Select(operation => operation.ProductionOperationId), dto.Workers, ct);
            if (!eligibility.IsSuccess)
                return Result<int>.Failure(eligibility.Message, eligibility.ErrorCode);
            int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
            var now = _dateTime?.UtcNow ?? DateTime.UtcNow;

            var entity = new Domain.Entities.Core.JobCard
            {
                BranchId = dto.BranchId,
                PlantId = dto.PlantId,
                ProductionOrderId = dto.ProductionOrderId,
                JobCardNo = jobCardNumber,
                AssignedUserId = dto.AssignedUserId > 0 ? dto.AssignedUserId : null,
                SupervisorUserId = dto.SupervisorUserId > 0 ? dto.SupervisorUserId : null,
                TeamHeadUserId = dto.TeamHeadUserId > 0 ? dto.TeamHeadUserId : null,
                StatusId = dto.StatusId,
                IsActive = dto.IsActive,
                IsDelete = false,
                CreatedBy = userId,
                CreatedOn = now,
                UpdatedBy = userId,
                UpdatedOn = now
            };

            _context.JobCard.Add(entity);
            await _context.SaveChangesAsync(ct);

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

            if (dto.Operations.Count > 0 || dto.Workers.Count > 0)
                await _context.SaveChangesAsync(ct);

            string msg = "Job Card created successfully.";
            if (eligibility.Data is "ASSIGNED" or "IN_PROGRESS" or "COMPLETED" && entity.IsActive)
            {
                var autoRes = await StageAutoGenerationHelper.TryGeneratePendingHeatingChargeAsync(_context, entity.ProductionOrderId, userId, ct, _docNoGenerator);
                msg = autoRes.Message;
            }

            return Result<int>.Success(entity.Id, msg);
        }, cancellationToken);
    }
}
