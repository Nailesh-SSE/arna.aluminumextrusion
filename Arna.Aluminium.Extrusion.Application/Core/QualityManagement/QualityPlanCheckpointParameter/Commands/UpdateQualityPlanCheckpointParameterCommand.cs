using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Commands;

public record UpdateQualityPlanCheckpointParameterCommand(QualityPlanCheckpointParameterRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityPlanCheckpointParameterCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityPlanCheckpointParameterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityPlanCheckpointParameterCommand request, CancellationToken ct)
    {
        var entity = await context.QualityPlanCheckpointParameter
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityPlanCheckpointParameter record not found in your scope.");

        entity.QualityPlanCheckpointId = request.Dto.QualityPlanCheckpointId;
        entity.QualityParameterId = request.Dto.QualityParameterId;
        entity.SequenceNo = request.Dto.SequenceNo;
        entity.LowerLimit = request.Dto.LowerLimit;
        entity.UpperLimit = request.Dto.UpperLimit;
        entity.TargetValue = request.Dto.TargetValue;
        entity.SpecificationText = request.Dto.SpecificationText;
        entity.SamplingQuantity = request.Dto.SamplingQuantity;
        entity.SamplingUomId = request.Dto.SamplingUomId;
        entity.IsMandatory = request.Dto.IsMandatory;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityPlanCheckpointParameter updated successfully.");
    }
}