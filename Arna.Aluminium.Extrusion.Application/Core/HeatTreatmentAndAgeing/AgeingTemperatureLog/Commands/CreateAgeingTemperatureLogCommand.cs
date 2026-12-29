using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;

public record CreateAgeingTemperatureLogCommand(AgeingTemperatureLogRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateAgeingTemperatureLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateAgeingTemperatureLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAgeingTemperatureLogCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.AgeingTemperatureLog
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            AgeingBatchId = request.Dto.AgeingBatchId,
            RecordedAt = request.Dto.RecordedAt,
            ZoneNo = request.Dto.ZoneNo,
            Temperature = request.Dto.Temperature,
            TargetTemperature = request.Dto.TargetTemperature,
            RecordedByUserId = request.Dto.RecordedByUserId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.AgeingTemperatureLog.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingTemperatureLog created successfully.");
    }
}