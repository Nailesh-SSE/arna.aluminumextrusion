using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Commands;

public record CreateQualityPlanCheckpointParameterCommand(QualityPlanCheckpointParameterRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityPlanCheckpointParameterCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityPlanCheckpointParameterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityPlanCheckpointParameterCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityPlanCheckpointParameter
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            QualityPlanCheckpointId = request.Dto.QualityPlanCheckpointId,
            QualityParameterId = request.Dto.QualityParameterId,
            SequenceNo = request.Dto.SequenceNo,
            LowerLimit = request.Dto.LowerLimit,
            UpperLimit = request.Dto.UpperLimit,
            TargetValue = request.Dto.TargetValue,
            SpecificationText = request.Dto.SpecificationText,
            SamplingQuantity = request.Dto.SamplingQuantity,
            SamplingUomId = request.Dto.SamplingUomId,
            IsMandatory = request.Dto.IsMandatory,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityPlanCheckpointParameter.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityPlanCheckpointParameter created successfully.");
    }
}