using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;

public record RecordPackingMaterialUsageCommand(
    RecordPackingMaterialUsageDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class RecordPackingMaterialUsageCommandHandler(IApplicationDbContext context)
    : IRequestHandler<RecordPackingMaterialUsageCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RecordPackingMaterialUsageCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.Quantity <= 0)
            return Result<int>.Failure("Usage quantity must be greater than zero.");

        // Idempotency check
        if (dto.RequestKey != Guid.Empty)
        {
            var existing = await context.PackingMaterialUsage.AsNoTracking()
                .FirstOrDefaultAsync(u => u.RequestKey == dto.RequestKey && u.BranchId == request.BranchId && !u.IsDelete, ct);
            if (existing != null)
                return Result<int>.Success(existing.Id, "Packing material usage already recorded (idempotent).");
        }

        var bundle = await context.Bundle.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == dto.BundleId && b.BranchId == request.BranchId && b.PlantId == request.PlantId && !b.IsDelete, ct);
        if (bundle == null)
            return Result<int>.Failure("Bundle not found in your scope.");

        var stock = await context.StockBalance
            .FirstOrDefaultAsync(s => s.Id == dto.StockBalanceId
                                      && s.BranchId == request.BranchId
                                      && s.PlantId == request.PlantId
                                      && s.ItemId == dto.PackingMaterialId
                                      && !s.IsDelete, ct);
        if (stock == null)
            return Result<int>.Failure("Packing material stock balance record not found in your plant scope.");

        var available = stock.Quantity - stock.ReservedQuantity;
        if (available < dto.Quantity)
            return Result<int>.Failure($"Insufficient packing material stock. Available: {available}, Requested: {dto.Quantity}.");

        stock.Quantity -= dto.Quantity;
        stock.UpdatedBy = request.UserId;
        stock.UpdatedOn = DateTime.UtcNow;

        var usage = new Domain.Entities.Core.PackingMaterialUsage
        {
            CompanyId = bundle.CompanyId,
            BranchId = bundle.BranchId,
            PlantId = bundle.PlantId,
            BundleId = bundle.Id,
            PackingMaterialId = dto.PackingMaterialId,
            StockBalanceId = dto.StockBalanceId,
            Quantity = dto.Quantity,
            UomId = dto.UomId,
            Weight = dto.Weight,
            RequestKey = dto.RequestKey == Guid.Empty ? Guid.NewGuid() : dto.RequestKey,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };
        context.PackingMaterialUsage.Add(usage);

        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<int>.Failure("Stock balance was updated by another user. Please refresh and retry.");
        }

        return Result<int>.Success(usage.Id, "Packing material usage recorded.");
    }
}
