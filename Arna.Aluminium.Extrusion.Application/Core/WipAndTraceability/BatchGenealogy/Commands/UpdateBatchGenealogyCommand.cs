using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;

public record UpdateBatchGenealogyCommand(BatchGenealogyRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateBatchGenealogyCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateBatchGenealogyCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateBatchGenealogyCommand request, CancellationToken ct)
    {
        var entity = await context.BatchGenealogy
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("BatchGenealogy record not found in your scope.");

        entity.ParentBatchId = request.Dto.ParentBatchId;
        entity.ChildBatchId = request.Dto.ChildBatchId;
        entity.GenealogyType = request.Dto.GenealogyType;
        entity.ProductionOperationId = request.Dto.ProductionOperationId;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.Weight = request.Dto.Weight;
        entity.TransactionDateTime = request.Dto.TransactionDateTime;
        entity.PerformedByUserId = request.Dto.PerformedByUserId;
        entity.EventKey = request.Dto.EventKey;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BatchGenealogy updated successfully.");
    }
}