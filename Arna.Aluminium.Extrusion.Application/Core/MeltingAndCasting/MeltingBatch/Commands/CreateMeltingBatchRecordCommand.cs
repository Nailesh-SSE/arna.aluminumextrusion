using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Commands;

public record CreateMeltingBatchRecordCommand(MeltingBatchRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateMeltingBatchRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateMeltingBatchRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateMeltingBatchRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.MeltingBatch
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            MachineId = request.Dto.MachineId,
            Code = request.Dto.Code,
            HeatNo = request.Dto.HeatNo,
            TargetAlloyId = request.Dto.TargetAlloyId,
            ActualAlloyId = request.Dto.ActualAlloyId,
            StartTime = request.Dto.StartTime,
            EndTime = request.Dto.EndTime,
            OperatorUserId = request.Dto.OperatorUserId,
            SupervisorUserId = request.Dto.SupervisorUserId,
            TotalInputWeight = request.Dto.TotalInputWeight,
            TotalOutputWeight = request.Dto.TotalOutputWeight,
            RejectedWeight = request.Dto.RejectedWeight,
            StatusId = request.Dto.StatusId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.MeltingBatch.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingBatch created successfully.");
    }
}