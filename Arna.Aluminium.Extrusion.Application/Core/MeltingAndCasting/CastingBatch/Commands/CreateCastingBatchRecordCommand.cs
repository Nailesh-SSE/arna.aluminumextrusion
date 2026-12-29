using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Commands;

public record CreateCastingBatchRecordCommand(CastingBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateCastingBatchRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateCastingBatchRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCastingBatchRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.CastingBatch
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BatchNo = request.Dto.BatchNo,
            MachineId = request.Dto.MachineId,
            AlloyId = request.Dto.AlloyId,
            Diameter = request.Dto.Diameter,
            Weight = request.Dto.Weight,
            StartTime = request.Dto.StartTime,
            EndTime = request.Dto.EndTime,
            OperatorUserId = request.Dto.OperatorUserId,
            StatusId = request.Dto.StatusId,
            BilletCastMasterId = request.Dto.BilletCastMasterId,
            NoOfBillets = request.Dto.NoOfBillets,
            WarehouseLocationId = request.Dto.WarehouseLocationId,
            OutputQuantity = request.Dto.OutputQuantity,
            OutputUomId = request.Dto.OutputUomId,
            LossWeight = request.Dto.LossWeight,
            OutputLotId = request.Dto.OutputLotId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.CastingBatch.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "CastingBatch created successfully.");
    }
}