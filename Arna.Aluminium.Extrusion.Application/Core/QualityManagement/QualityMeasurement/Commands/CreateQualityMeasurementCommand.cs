using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Commands;

public record CreateQualityMeasurementCommand(QualityMeasurementRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityMeasurementCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityMeasurementCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityMeasurementCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityMeasurement
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            QualityInspectionResultId = request.Dto.QualityInspectionResultId,
            MeasurementPoint = request.Dto.MeasurementPoint,
            ReadingSequence = request.Dto.ReadingSequence,
            Value = request.Dto.Value,
            MeasuredAt = request.Dto.MeasuredAt,
            MeasuredByUserId = request.Dto.MeasuredByUserId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityMeasurement.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityMeasurement created successfully.");
    }
}