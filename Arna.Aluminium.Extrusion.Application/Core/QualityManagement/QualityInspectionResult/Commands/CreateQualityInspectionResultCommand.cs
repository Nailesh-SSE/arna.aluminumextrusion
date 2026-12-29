using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Commands;

public record CreateQualityInspectionResultCommand(QualityInspectionResultRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityInspectionResultCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityInspectionResultCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityInspectionResultCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityInspectionResult
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            QualityCheckId = request.Dto.QualityCheckId,
            TestCode = request.Dto.TestCode,
            MeasuredValue = request.Dto.MeasuredValue,
            TextValue = request.Dto.TextValue,
            UomId = request.Dto.UomId,
            LowerLimit = request.Dto.LowerLimit,
            UpperLimit = request.Dto.UpperLimit,
            ResultStatus = request.Dto.ResultStatus,
            QualityParameterId = request.Dto.QualityParameterId,
            QualityInspectionSampleId = request.Dto.QualityInspectionSampleId,
            QualityPlanCheckpointParameterId = request.Dto.QualityPlanCheckpointParameterId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityInspectionResult.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityInspectionResult created successfully.");
    }
}