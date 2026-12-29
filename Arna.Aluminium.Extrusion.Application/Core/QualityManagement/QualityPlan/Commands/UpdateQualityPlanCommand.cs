using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlan.Commands;

public record UpdateQualityPlanCommand(QualityPlanRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityPlanCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityPlanCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityPlanCommand request, CancellationToken ct)
    {
        var entity = await context.QualityPlan
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityPlan record not found in your scope.");

        entity.QualityPlanCode = request.Dto.QualityPlanCode;
        entity.ProfileId = request.Dto.ProfileId;
        entity.CustomerId = request.Dto.CustomerId;
        entity.VersionNo = request.Dto.VersionNo;
        entity.EffectiveFrom = request.Dto.EffectiveFrom;
        entity.EffectiveTo = request.Dto.EffectiveTo;
        entity.StatusId = request.Dto.StatusId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityPlan updated successfully.");
    }
}