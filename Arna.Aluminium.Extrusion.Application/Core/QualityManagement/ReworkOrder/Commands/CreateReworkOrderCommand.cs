using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;

public record CreateReworkOrderCommand(CreateReworkOrderDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateReworkOrderCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateReworkOrderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateReworkOrderCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.PlannedQuantity <= 0) return Result<int>.Failure("Planned rework quantity must be greater than zero.");

        var ncr = await context.NonConformance.AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == dto.NonConformanceId && n.BranchId == request.BranchId && !n.IsDelete, ct);
        if (ncr == null) return Result<int>.Failure("NonConformance record not found in your scope.");

        var wip = await context.WIPBatch.AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == dto.SourceWIPBatchId && w.BranchId == request.BranchId && !w.IsDelete, ct);
        if (wip == null) return Result<int>.Failure("Source WIPBatch not found in your scope.");

        var openStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.ReworkOrder, StatusConstants.Codes.Open, ct);
        var order = new Domain.Entities.Core.ReworkOrder
        {
            CompanyId = ncr.CompanyId, BranchId = ncr.BranchId, PlantId = ncr.PlantId,
            ReworkNo = DownstreamScopeHelper.GenerateDocNo("RWK", ncr.PlantId),
            NonConformanceId = ncr.Id, ProductionBatchId = wip.ProductionBatchId, SourceWIPBatchId = wip.Id,
            ReworkProcessId = dto.ReworkProcessId, PlannedQuantity = dto.PlannedQuantity, PlannedWeight = dto.PlannedWeight,
            UomId = wip.UomId, PlannedByUserId = request.UserId, StatusId = openStatus,
            IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.ReworkOrder.Add(order);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(order.Id, $"Rework order {order.ReworkNo} created.");
    }
}
