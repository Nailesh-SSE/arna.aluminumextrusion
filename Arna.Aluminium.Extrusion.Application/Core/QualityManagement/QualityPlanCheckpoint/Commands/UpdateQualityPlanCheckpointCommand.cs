using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Commands;

public record UpdateQualityPlanCheckpointCommand(QualityPlanCheckpointRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityPlanCheckpointCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityPlanCheckpointCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityPlanCheckpointCommand request, CancellationToken ct)
    {
        var entity = await context.QualityPlanCheckpoint
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityPlanCheckpoint record not found in your scope.");

        entity.QualityPlanId = request.Dto.QualityPlanId;
        entity.SequenceNo = request.Dto.SequenceNo;
        entity.ProcessId = request.Dto.ProcessId;
        entity.CheckpointCode = request.Dto.CheckpointCode;
        entity.CheckpointName = request.Dto.CheckpointName;
        entity.InspectionType = request.Dto.InspectionType;
        entity.IsMandatory = request.Dto.IsMandatory;
        entity.SamplingMethod = request.Dto.SamplingMethod;
        entity.Description = request.Dto.Description;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityPlanCheckpoint updated successfully.");
    }
}