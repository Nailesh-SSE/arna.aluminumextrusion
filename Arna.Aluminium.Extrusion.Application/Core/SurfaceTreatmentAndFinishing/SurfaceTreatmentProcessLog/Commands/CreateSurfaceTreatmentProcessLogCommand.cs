using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;

public record CreateSurfaceTreatmentProcessLogCommand(SurfaceTreatmentProcessLogRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateSurfaceTreatmentProcessLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateSurfaceTreatmentProcessLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSurfaceTreatmentProcessLogCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.SurfaceTreatmentProcessLog
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            SurfaceTreatmentOrderId = request.Dto.SurfaceTreatmentOrderId,
            MachineId = request.Dto.MachineId,
            SequenceNo = request.Dto.SequenceNo,
            TreatmentMasterId = request.Dto.TreatmentMasterId,
            OperatorUserId = request.Dto.OperatorUserId,
            StartTime = request.Dto.StartTime,
            EndTime = request.Dto.EndTime,
            InputQuantity = request.Dto.InputQuantity,
            OutputQuantity = request.Dto.OutputQuantity,
            InputWeight = request.Dto.InputWeight,
            OutputWeight = request.Dto.OutputWeight,
            ParameterData = request.Dto.ParameterData,
            StatusId = request.Dto.StatusId,
            SurfaceTreatmentItemId = request.Dto.SurfaceTreatmentItemId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.SurfaceTreatmentProcessLog.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceTreatmentProcessLog created successfully.");
    }
}