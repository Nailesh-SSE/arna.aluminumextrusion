using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Commands;

public record CreateMeltingProcessLogCommand(MeltingProcessLogRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateMeltingProcessLogCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateMeltingProcessLogCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateMeltingProcessLogCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.MeltingProcessLog
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            MeltingBatchId = request.Dto.MeltingBatchId,
            ProcessId = request.Dto.ProcessId,
            StartTime = request.Dto.StartTime,
            EndTime = request.Dto.EndTime,
            UserId = request.Dto.UserId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.MeltingProcessLog.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingProcessLog created successfully.");
    }
}