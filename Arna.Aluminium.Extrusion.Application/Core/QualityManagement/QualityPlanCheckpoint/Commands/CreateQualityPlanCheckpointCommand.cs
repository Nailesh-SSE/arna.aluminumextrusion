using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Commands;

public record CreateQualityPlanCheckpointCommand(QualityPlanCheckpointRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityPlanCheckpointCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityPlanCheckpointCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityPlanCheckpointCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityPlanCheckpoint
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            QualityPlanId = request.Dto.QualityPlanId,
            SequenceNo = request.Dto.SequenceNo,
            ProcessId = request.Dto.ProcessId,
            CheckpointCode = request.Dto.CheckpointCode,
            CheckpointName = request.Dto.CheckpointName,
            InspectionType = request.Dto.InspectionType,
            IsMandatory = request.Dto.IsMandatory,
            SamplingMethod = request.Dto.SamplingMethod,
            Description = request.Dto.Description,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityPlanCheckpoint.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityPlanCheckpoint created successfully.");
    }
}