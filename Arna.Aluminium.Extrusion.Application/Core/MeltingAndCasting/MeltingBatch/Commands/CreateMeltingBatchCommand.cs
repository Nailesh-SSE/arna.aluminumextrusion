using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;

public record CreateMeltingBatchCommand(CreateMeltingBatchDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateMeltingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateMeltingBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateMeltingBatchCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (string.IsNullOrWhiteSpace(dto.HeatNo)) return Result<int>.Failure("Heat number is required.");
        if (dto.TotalInputWeight <= 0) return Result<int>.Failure("Total input weight must be greater than zero.");

        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var dup = await context.MeltingBatch.AsNoTracking().AnyAsync(m => m.BranchId == request.BranchId && m.PlantId == request.PlantId && m.HeatNo == dto.HeatNo.Trim() && !m.IsDelete, ct);
        if (dup) return Result<int>.Failure($"Heat number '{dto.HeatNo}' already exists in this plant.");

        var statusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.MeltingBatch, StatusConstants.Codes.InProcess, ct);
        var batch = new Domain.Entities.Core.MeltingBatch
        {
            CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
            Code = DownstreamScopeHelper.GenerateDocNo("MLT", request.PlantId), HeatNo = dto.HeatNo.Trim(),
            MachineId = dto.MachineId, TargetAlloyId = dto.TargetAlloyId, StartTime = DateTime.UtcNow,
            OperatorUserId = request.UserId, TotalInputWeight = dto.TotalInputWeight, TotalOutputWeight = 0m, RejectedWeight = 0m, StatusId = statusId,
            IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.MeltingBatch.Add(batch);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(batch.Id, $"Melting batch {batch.Code} (Heat {batch.HeatNo}) created.");
    }
}
