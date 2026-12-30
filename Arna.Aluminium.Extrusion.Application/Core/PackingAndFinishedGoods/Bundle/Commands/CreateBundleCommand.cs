using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;

public record CreateBundleCommand(CreateBundleDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateBundleCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBundleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBundleCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.Quantity <= 0 || dto.NetWeight <= 0) return Result<int>.Failure("Bundle quantity and net weight must be greater than zero.");
        if (dto.TareWeight < 0) return Result<int>.Failure("Tare weight cannot be negative.");
        if (Math.Abs(dto.GrossWeight - (dto.NetWeight + dto.TareWeight)) > 0.001m) return Result<int>.Failure("Gross weight must equal Net weight + Tare weight.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var item = await context.PackingOrderItem.FirstOrDefaultAsync(i => i.Id == dto.PackingOrderItemId && i.BranchId == request.BranchId && i.PlantId == request.PlantId && !i.IsDelete, token);
            if (item == null) return Result<int>.Failure("Packing order item not found in your scope.");

            var bundled = await context.Bundle.AsNoTracking().Where(b => b.PackingOrderItemId == item.Id && !b.IsDelete).SumAsync(b => (decimal?)b.Quantity, token) ?? 0m;
            if (bundled + dto.Quantity > item.RequiredQuantity) return Result<int>.Failure($"Bundled quantity ({bundled + dto.Quantity}) exceeds required quantity ({item.RequiredQuantity}).");

            var sealedStatus = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.Bundle, StatusConstants.Codes.Sealed, token);

            var bundleNo = DownstreamScopeHelper.GenerateDocNo("BND", request.PlantId);
            var bundle = new Domain.Entities.Core.Bundle
            {
                CompanyId = item.CompanyId, BranchId = item.BranchId, PlantId = item.PlantId, BundleNo = bundleNo,
                PackingOrderId = item.PackingOrderId, PackingOrderItemId = item.Id, ProductionBatchId = item.ProductionBatchId,
                ItemId = item.ItemId, PackingSpecificationId = item.PackingSpecificationId, PackingTypeId = item.PackingTypeId,
                Quantity = dto.Quantity, UomId = item.UomId, NetWeight = dto.NetWeight, GrossWeight = dto.GrossWeight,
                StatusId = sealedStatus, PackedByUserId = request.UserId, PackedOn = DateTime.UtcNow,
                IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            };
            context.Bundle.Add(bundle);
            await context.SaveChangesAsync(token);

            var label = new Domain.Entities.Core.BarcodeLabel
            {
                CompanyId = item.CompanyId, BranchId = item.BranchId, PlantId = item.PlantId,
                BarcodeType = string.IsNullOrWhiteSpace(dto.BarcodeType) ? "QR" : dto.BarcodeType.Trim().ToUpperInvariant(),
                BarcodeValue = $"AE-{bundleNo}", EntityType = "Bundle", EntityId = bundle.Id, LabelType = "BUNDLE_TAG",
                PrintStatus = "PENDING", IsPrimary = true, EntityReferenceNo = bundleNo,
                IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            };
            context.BarcodeLabel.Add(label);
            await context.SaveChangesAsync(token);

            bundle.BarcodeId = label.Id;
            await context.SaveChangesAsync(token);
            return Result<int>.Success(bundle.Id, $"Bundle {bundle.BundleNo} created with barcode {label.BarcodeValue}.");
        }, ct);
    }
}
