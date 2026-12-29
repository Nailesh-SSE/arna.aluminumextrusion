using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlan.Commands;

public record CreateQualityPlanRecordCommand(QualityPlanRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityPlanRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityPlanRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityPlanRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityPlan
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            QualityPlanCode = request.Dto.QualityPlanCode,
            ProfileId = request.Dto.ProfileId,
            CustomerId = request.Dto.CustomerId,
            VersionNo = request.Dto.VersionNo,
            EffectiveFrom = request.Dto.EffectiveFrom,
            EffectiveTo = request.Dto.EffectiveTo,
            StatusId = request.Dto.StatusId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityPlan.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityPlan created successfully.");
    }
}