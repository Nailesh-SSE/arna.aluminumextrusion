using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;

public record CreateBatchGenealogyCommand(BatchGenealogyRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateBatchGenealogyCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBatchGenealogyCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBatchGenealogyCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.BatchGenealogy
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ParentBatchId = request.Dto.ParentBatchId,
            ChildBatchId = request.Dto.ChildBatchId,
            GenealogyType = request.Dto.GenealogyType,
            ProductionOperationId = request.Dto.ProductionOperationId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            TransactionDateTime = request.Dto.TransactionDateTime,
            PerformedByUserId = request.Dto.PerformedByUserId,
            EventKey = request.Dto.EventKey,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.BatchGenealogy.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BatchGenealogy created successfully.");
    }
}