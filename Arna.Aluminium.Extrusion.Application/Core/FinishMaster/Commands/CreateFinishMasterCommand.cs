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

public class CreateFinishMasterCommand : IRequest<Result<int>>
{
    public CreateFinishMasterDto Dto { get; set; } = new();

    public CreateFinishMasterCommand() { }
    public CreateFinishMasterCommand(CreateFinishMasterDto dto) => Dto = dto;
}

public class CreateFinishMasterCommandHandler : IRequestHandler<CreateFinishMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateFinishMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateFinishMasterCommand request, CancellationToken cancellationToken)
    {
        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var exists = await _context.FinishMaster
            .AnyAsync(f => f.BranchId == request.Dto.BranchId &&
                           f.FinishCode.ToLower() == request.Dto.FinishCode.Trim().ToLower() &&
                           !f.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A finish with this code already exists for the branch.");

        // Validate Treatment Steps
        if (request.Dto.TreatmentSteps != null && request.Dto.TreatmentSteps.Any())
        {
            var invalidSeq = request.Dto.TreatmentSteps.Any(s => s.SequenceNo <= 0);
            if (invalidSeq)
                return Result<int>.Failure("All treatment step sequence numbers must be greater than zero.");

            var duplicateSeq = request.Dto.TreatmentSteps
                .GroupBy(s => s.SequenceNo)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateSeq.Any())
                return Result<int>.Failure($"Duplicate treatment sequence number {duplicateSeq.First()} found. Sequence numbers must be unique within a finish.");

            var treatmentIds = request.Dto.TreatmentSteps.Select(s => s.TreatmentMasterId).Distinct().ToList();
            var validTreatments = await _context.TreatmentMaster.AsNoTracking()
                .Where(t => treatmentIds.Contains(t.Id) && t.BranchId == request.Dto.BranchId && !t.IsDelete)
                .Select(t => t.Id)
                .ToListAsync(cancellationToken);

            if (validTreatments.Count != treatmentIds.Count)
                return Result<int>.Failure("One or more selected surface treatments do not exist or belong to another branch.");
        }

        var entity = new Domain.Entities.Core.FinishMaster
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            FinishCode = request.Dto.FinishCode.Trim().ToUpper(),
            FinishName = request.Dto.FinishName.Trim(),
            FinishCategory = request.Dto.FinishCategory.Trim(),
            Description = request.Dto.Description?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _context.FinishMaster.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            if (request.Dto.TreatmentSteps != null && request.Dto.TreatmentSteps.Any())
            {
                var steps = request.Dto.TreatmentSteps.Select(s => new Domain.Entities.Core.FinishTreatmentMapping
                {
                    FinishMasterId = entity.Id,
                    SequenceNo = s.SequenceNo,
                    TreatmentMasterId = s.TreatmentMasterId,
                    StepDescription = s.StepDescription?.Trim(),
                    IsActive = s.IsActive,
                    IsDelete = false,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.CreatedBy,
                    UpdatedOn = DateTime.Now
                }).ToList();

                _context.FinishTreatmentMapping.AddRange(steps);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return Result<int>.Success(entity.Id, "Finish created successfully with treatment steps.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<int>.Failure($"Failed to create finish: {ex.Message}");
        }
    }
}
