using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkResult.Commands;

public record UpdateReworkResultCommand(ReworkResultRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateReworkResultCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateReworkResultCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateReworkResultCommand request, CancellationToken ct)
    {
        var entity = await context.ReworkResult
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("ReworkResult record not found in your scope.");

        entity.ReworkOrderId = request.Dto.ReworkOrderId;
        entity.CompletionDate = request.Dto.CompletionDate;
        entity.GoodQuantity = request.Dto.GoodQuantity;
        entity.RejectedQuantity = request.Dto.RejectedQuantity;
        entity.CompletedByUserId = request.Dto.CompletedByUserId;
        entity.GoodWeight = request.Dto.GoodWeight;
        entity.RejectedWeight = request.Dto.RejectedWeight;
        entity.OutputWIPBatchId = request.Dto.OutputWIPBatchId;
        entity.ProductionRejectionId = request.Dto.ProductionRejectionId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "ReworkResult updated successfully.");
    }
}