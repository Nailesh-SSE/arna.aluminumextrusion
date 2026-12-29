using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Commands;

public class UpdateFinishMasterCommand : IRequest<Result>
{
    public UpdateFinishMasterDto Dto { get; set; } = new();

    public UpdateFinishMasterCommand() { }
    public UpdateFinishMasterCommand(UpdateFinishMasterDto dto) => Dto = dto;
}

public class UpdateFinishMasterCommandHandler : IRequestHandler<UpdateFinishMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateFinishMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateFinishMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.FinishMaster
            .FirstOrDefaultAsync(f => f.Id == request.Dto.Id && !f.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Finish not found.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected plant does not belong to the selected branch.");

        var exists = await _context.FinishMaster
            .AnyAsync(f => f.BranchId == request.Dto.BranchId &&
                           f.FinishCode.ToLower() == request.Dto.FinishCode.Trim().ToLower() &&
                           f.Id != request.Dto.Id &&
                           !f.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another finish with this code already exists for the branch.");

        // Validate active steps
        var activeSteps = request.Dto.TreatmentSteps.Where(s => !s.IsDelete).ToList();
        if (activeSteps.Any(s => s.SequenceNo <= 0))
            return Result.Failure("All treatment step sequence numbers must be greater than zero.");

        var duplicateSeq = activeSteps
            .GroupBy(s => s.SequenceNo)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateSeq.Any())
            return Result.Failure($"Duplicate treatment sequence number {duplicateSeq.First()} found. Sequence numbers must be unique within a finish.");

        var treatmentIds = activeSteps.Select(s => s.TreatmentMasterId).Distinct().ToList();
        var validTreatments = await _context.TreatmentMaster.AsNoTracking()
            .Where(t => treatmentIds.Contains(t.Id) && t.BranchId == request.Dto.BranchId && !t.IsDelete)
            .Select(t => t.Id)
            .ToListAsync(cancellationToken);

        if (validTreatments.Count != treatmentIds.Count)
            return Result.Failure("One or more selected surface treatments do not exist or belong to another branch.");

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.BranchId = request.Dto.BranchId;
            entity.PlantId = request.Dto.PlantId;
            entity.FinishCode = request.Dto.FinishCode.Trim().ToUpper();
            entity.FinishName = request.Dto.FinishName.Trim();
            entity.FinishCategory = request.Dto.FinishCategory.Trim();
            entity.Description = request.Dto.Description?.Trim();
            entity.IsActive = request.Dto.IsActive;
            entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            entity.UpdatedOn = DateTime.Now;

            // Reconcile child treatment steps
            var existingSteps = await _context.FinishTreatmentMapping
                .Where(s => s.FinishMasterId == entity.Id && !s.IsDelete)
                .ToListAsync(cancellationToken);

            var submittedStepIds = request.Dto.TreatmentSteps.Where(s => s.Id > 0).Select(s => s.Id).ToList();

            // 1. Soft-delete steps not present in submitted list or explicitly marked IsDelete
            foreach (var existingStep in existingSteps)
            {
                var submitted = request.Dto.TreatmentSteps.FirstOrDefault(s => s.Id == existingStep.Id);
                if (submitted == null || submitted.IsDelete)
                {
                    existingStep.IsDelete = true;
                    existingStep.IsActive = false;
                    existingStep.UpdatedOn = DateTime.Now;
                    existingStep.UpdatedBy = entity.UpdatedBy;
                }
            }

            // 2. Update existing steps
            foreach (var submittedStep in request.Dto.TreatmentSteps.Where(s => s.Id > 0 && !s.IsDelete))
            {
                var existingStep = existingSteps.FirstOrDefault(s => s.Id == submittedStep.Id);
                if (existingStep != null)
                {
                    existingStep.SequenceNo = submittedStep.SequenceNo;
                    existingStep.TreatmentMasterId = submittedStep.TreatmentMasterId;
                    existingStep.StepDescription = submittedStep.StepDescription?.Trim();
                    existingStep.IsActive = submittedStep.IsActive;
                    existingStep.UpdatedOn = DateTime.Now;
                    existingStep.UpdatedBy = entity.UpdatedBy;
                }
            }

            // 3. Insert newly added steps
            foreach (var newStep in request.Dto.TreatmentSteps.Where(s => s.Id <= 0 && !s.IsDelete))
            {
                _context.FinishTreatmentMapping.Add(new Domain.Entities.Core.FinishTreatmentMapping
                {
                    FinishMasterId = entity.Id,
                    SequenceNo = newStep.SequenceNo,
                    TreatmentMasterId = newStep.TreatmentMasterId,
                    StepDescription = newStep.StepDescription?.Trim(),
                    IsActive = newStep.IsActive,
                    IsDelete = false,
                    CreatedBy = entity.UpdatedBy ?? 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.UpdatedBy,
                    UpdatedOn = DateTime.Now
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success("Finish and treatment steps updated successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure($"Failed to update finish: {ex.Message}");
        }
    }
}
