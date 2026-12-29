using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;

public record CreateQualityPlanCommand(CreateQualityPlanDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityPlanCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityPlanCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityPlanCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (string.IsNullOrWhiteSpace(dto.QualityPlanCode)) return Result<int>.Failure("Quality plan code is required.");

        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var statusCode = dto.ActivateImmediately ? StatusConstants.Codes.Approved : StatusConstants.Codes.Draft;
        var statusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.QualityPlan, statusCode, ct);

        if (dto.ActivateImmediately)
        {
            var overlap = await context.QualityPlan.AsNoTracking().AnyAsync(p =>
                p.BranchId == request.BranchId && p.PlantId == request.PlantId && !p.IsDelete &&
                p.ProfileId == dto.ProfileId && p.CustomerId == dto.CustomerId && p.StatusId == statusId &&
                (p.EffectiveTo == null || p.EffectiveTo >= dto.EffectiveFrom) &&
                (dto.EffectiveTo == null || p.EffectiveFrom <= dto.EffectiveTo), ct);
            if (overlap) return Result<int>.Failure("An approved QualityPlan already overlaps this effective date range.");
        }

        var plan = new Domain.Entities.Core.QualityPlan
        {
            CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
            QualityPlanCode = dto.QualityPlanCode.Trim(), ProfileId = dto.ProfileId, CustomerId = dto.CustomerId,
            VersionNo = dto.VersionNo > 0 ? dto.VersionNo : 1, EffectiveFrom = dto.EffectiveFrom, EffectiveTo = dto.EffectiveTo, StatusId = statusId,
            IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.QualityPlan.Add(plan);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(plan.Id, $"Quality plan {plan.QualityPlanCode} v{plan.VersionNo} created.");
    }
}
