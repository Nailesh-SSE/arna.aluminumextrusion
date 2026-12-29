using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Commands;

public record CreateQualityInspectionSampleCommand(QualityInspectionSampleRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityInspectionSampleCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityInspectionSampleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityInspectionSampleCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityInspectionSample
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            QualityCheckId = request.Dto.QualityCheckId,
            SampleNo = request.Dto.SampleNo,
            SampleIdentifier = request.Dto.SampleIdentifier,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityInspectionSample.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityInspectionSample created successfully.");
    }
}