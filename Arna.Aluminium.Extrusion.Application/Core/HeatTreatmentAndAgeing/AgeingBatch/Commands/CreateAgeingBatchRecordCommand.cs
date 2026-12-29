using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Commands;

public record CreateAgeingBatchRecordCommand(AgeingBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateAgeingBatchRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateAgeingBatchRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAgeingBatchRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.AgeingBatch
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            Code = request.Dto.Code,
            FurnaceId = request.Dto.FurnaceId,
            ChargeDate = request.Dto.ChargeDate,
            ChargeShiftId = request.Dto.ChargeShiftId,
            StartTime = request.Dto.StartTime,
            EndTime = request.Dto.EndTime,
            StatusId = request.Dto.StatusId,
            AgeingPlanId = request.Dto.AgeingPlanId,
            TargetTemperature = request.Dto.TargetTemperature,
            TargetSoakTimeMinutes = request.Dto.TargetSoakTimeMinutes,
            ActualPeakTemperature = request.Dto.ActualPeakTemperature,
            ActualSoakTimeMinutes = request.Dto.ActualSoakTimeMinutes,
            OperatorUserId = request.Dto.OperatorUserId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.AgeingBatch.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingBatch created successfully.");
    }
}