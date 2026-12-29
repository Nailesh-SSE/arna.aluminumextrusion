using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkResult.Commands;

public record CreateReworkResultCommand(ReworkResultRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateReworkResultCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateReworkResultCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateReworkResultCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.ReworkResult
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ReworkOrderId = request.Dto.ReworkOrderId,
            CompletionDate = request.Dto.CompletionDate,
            GoodQuantity = request.Dto.GoodQuantity,
            RejectedQuantity = request.Dto.RejectedQuantity,
            CompletedByUserId = request.Dto.CompletedByUserId,
            GoodWeight = request.Dto.GoodWeight,
            RejectedWeight = request.Dto.RejectedWeight,
            OutputWIPBatchId = request.Dto.OutputWIPBatchId,
            ProductionRejectionId = request.Dto.ProductionRejectionId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.ReworkResult.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ReworkResult created successfully.");
    }
}