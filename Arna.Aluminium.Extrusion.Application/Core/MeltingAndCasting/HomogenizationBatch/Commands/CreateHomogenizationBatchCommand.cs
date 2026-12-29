using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Commands;

public record CreateHomogenizationBatchCommand(HomogenizationBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateHomogenizationBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateHomogenizationBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateHomogenizationBatchCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.HomogenizationBatch
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BatchNo = request.Dto.BatchNo,
            FurnaceMachineProcessId = request.Dto.FurnaceMachineProcessId,
            TargetTemperature = request.Dto.TargetTemperature,
            TargetSoakTimeMinutes = request.Dto.TargetSoakTimeMinutes,
            ActualPeakTemperature = request.Dto.ActualPeakTemperature,
            ActualSoakTimeMinutes = request.Dto.ActualSoakTimeMinutes,
            StartTime = request.Dto.StartTime,
            EndTime = request.Dto.EndTime,
            OperatorUserId = request.Dto.OperatorUserId,
            StatusId = request.Dto.StatusId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.HomogenizationBatch.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "HomogenizationBatch created successfully.");
    }
}