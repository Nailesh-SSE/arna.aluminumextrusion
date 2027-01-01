using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;

public class UpdateGoodsReceiptCommand : IRequest<Result>
{
    public UpdateGoodsReceiptDto Dto { get; set; } = new();

    public UpdateGoodsReceiptCommand() { }
    public UpdateGoodsReceiptCommand(UpdateGoodsReceiptDto dto) => Dto = dto;
}

public class UpdateGoodsReceiptCommandHandler : IRequestHandler<UpdateGoodsReceiptCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateGoodsReceiptCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        var receipt = await _context.GoodsReceipt
            .FirstOrDefaultAsync(g => g.Id == request.Dto.Id && !g.IsDelete, cancellationToken);

        if (receipt == null)
            return Result.Failure("Goods receipt not found.");

        var currentGrStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == receipt.StatusId && !s.IsDelete)
            .Select(s => new { s.StatusCode, s.StatusName })
            .FirstOrDefaultAsync(cancellationToken);
        if (currentGrStatus?.StatusCode is "POSTED" or "PARTIAL_POSTED" or "QA_REJECTED" or "CANCELLED")
            return Result.Failure($"Cannot edit goods receipt because it is in '{currentGrStatus.StatusName}' status.");

        if (request.Dto.StatusId != receipt.StatusId)
        {
            var targetGrStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == request.Dto.StatusId && !s.IsDelete)
                .Select(s => new { s.StatusCode, s.StatusName })
                .FirstOrDefaultAsync(cancellationToken);
            if (targetGrStatus?.StatusCode is "POSTED" or "PARTIAL_POSTED" or "QA_REJECTED")
                return Result.Failure($"Goods receipt status cannot be manually set to '{targetGrStatus.StatusName}'. Use Post / Quality Check actions.");
        }

        var existingItemIds = await _context.GoodsReceiptItem
            .Where(i => i.GoodsReceiptId == receipt.Id && !i.IsDelete)
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);

        var existingLots = await _context.RawMaterialLot
            .Where(l => l.GoodsReceiptItemId.HasValue && existingItemIds.Contains(l.GoodsReceiptItemId.Value) && !l.IsDelete)
            .ToListAsync(cancellationToken);

        var lotIds = existingLots.Select(l => l.Id).ToList();
        var hasIssuedToProduction = await _context.MaterialIssueItem
            .AnyAsync(m => m.RawMaterialLotId.HasValue && lotIds.Contains(m.RawMaterialLotId.Value) && !m.IsDelete, cancellationToken);

        bool hasConsumedPieces = existingLots.Any(l => l.CurrentPieces < l.ReceivedPieces);

        if (hasIssuedToProduction || hasConsumedPieces)
        {
            return Result.Failure("Cannot edit goods receipt because material from this receipt has already been issued to manufacturing.");
        }

        var existingQc = await _context.QualityCheck.AsNoTracking()
            .FirstOrDefaultAsync(q => q.GoodsReceiptId == receipt.Id && !q.IsDelete, cancellationToken);
        if (existingQc != null)
        {
            var qcStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == existingQc.StatusId && !s.IsDelete, cancellationToken);
            if (qcStatus != null && qcStatus.StatusCode != "PENDING")
                return Result.Failure($"Cannot edit goods receipt because Quality Check ({existingQc.CheckNo}) is already in '{qcStatus.StatusName}' status.");
        }

        var itemIdsToCheck = request.Dto.Items.Where(i => !i.IsDelete).Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemIdsToCheck.Contains(it.Id) && !it.IsDelete)
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        foreach (var (itemDto, idx) in request.Dto.Items.Where(i => !i.IsDelete).Select((x, i) => (x, i + 1)))
        {
            if (itemMasters.TryGetValue(itemDto.ItemId, out var itm))
            {
                var itemType = (itm.ItemType ?? "RAW_MATERIAL").ToUpperInvariant();
                if (itemType == "DIE" && (!itemDto.DieId.HasValue || itemDto.DieId.Value <= 0))
                    return Result.Failure($"Line {idx}: Please select the DieMaster record for DIE item '{itm.ItemName}'.");
            }
        }

        var exists = await _context.GoodsReceipt
            .AnyAsync(g => g.Id != request.Dto.Id &&
                           g.BranchId == request.Dto.BranchId &&
                           g.PlantId == request.Dto.PlantId &&
                           g.GoodsReceiptNo.ToLower() == request.Dto.GoodsReceiptNo.Trim().ToLower() &&
                           !g.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another goods receipt with this number already exists.");

        var previousRemark = receipt.Remarks;
        receipt.BranchId = request.Dto.BranchId;
        receipt.PlantId = request.Dto.PlantId;
        receipt.GoodsReceiptNo = request.Dto.GoodsReceiptNo.Trim().ToUpper();
        receipt.SupplierId = request.Dto.SupplierId;
        receipt.ReceiptDateTime = request.Dto.ReceiptDateTime;
        receipt.PackingSlipNo = request.Dto.PackingSlipNo?.Trim();
        receipt.VehicleNumber = request.Dto.VehicleNumber?.Trim();
        receipt.StatusId = request.Dto.StatusId;
        receipt.ReceivedByUserId = request.Dto.ReceivedByUserId > 0 ? request.Dto.ReceivedByUserId : null;
        receipt.Remarks = request.Dto.Remarks?.Trim();
        receipt.IsActive = request.Dto.IsActive;
        receipt.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        receipt.UpdatedOn = DateTime.Now;

        var existingItems = await _context.GoodsReceiptItem
            .Where(i => i.GoodsReceiptId == receipt.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        int maxLineNo = existingItems.Any() ? existingItems.Max(i => i.LineNo) : 0;

        foreach (var itemDto in request.Dto.Items)
        {
            if (itemDto.Id > 0)
            {
                var existing = existingItems.FirstOrDefault(i => i.Id == itemDto.Id);
                if (existing != null)
                {
                    if (itemDto.IsDelete)
                    {
                        existing.IsDelete = true;
                        existing.IsActive = false;

                        var lot = existingLots.FirstOrDefault(l => l.GoodsReceiptItemId == existing.Id);
                        if (lot != null)
                        {
                            lot.IsDelete = true;
                            lot.IsActive = false;
                            lot.UpdatedBy = receipt.UpdatedBy ?? 1;
                            lot.UpdatedOn = DateTime.Now;

                            var stock = await _context.StockBalance.FirstOrDefaultAsync(sb => sb.RawMaterialLotId == lot.Id && !sb.IsDelete, cancellationToken);
                            if (stock != null)
                            {
                                stock.IsDelete = true;
                                stock.IsActive = false;
                                stock.UpdatedBy = receipt.UpdatedBy ?? 1;
                                stock.UpdatedOn = DateTime.Now;
                            }
                        }
                    }
                    else
                    {
                        existing.ItemId = itemDto.ItemId;
                        existing.AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null;
                        existing.ReceivedQuantity = itemDto.ReceivedQuantity;
                        existing.UomId = itemDto.UomId;
                        existing.ReceivedWeightKg = itemDto.ReceivedWeightKg;
                        existing.HeatNumber = itemDto.HeatNumber?.Trim();
                        existing.DiameterMm = itemDto.DiameterMm;
                        existing.LengthMm = itemDto.LengthMm;
                        existing.WarehouseId = itemDto.WarehouseId > 0 ? itemDto.WarehouseId : null;
                        existing.WarehouseLocationId = itemDto.WarehouseLocationId > 0 ? itemDto.WarehouseLocationId : null;
                        existing.DieId = itemDto.DieId > 0 ? itemDto.DieId : null;
                        existing.Remarks = itemDto.Remarks?.Trim();
                        existing.IsActive = itemDto.IsActive;

                        var lot = existingLots.FirstOrDefault(l => l.GoodsReceiptItemId == existing.Id);
                        if (lot != null)
                        {
                            lot.ItemId = existing.ItemId;
                            lot.AlloyId = existing.AlloyId ?? 1;
                            lot.ReceivedPieces = existing.ReceivedQuantity;
                            lot.CurrentPieces = existing.ReceivedQuantity;
                            lot.ReceivedWeightKg = existing.ReceivedWeightKg ?? 0;
                            lot.CurrentWeightKg = existing.ReceivedWeightKg ?? 0;
                            lot.HeatNumber = !string.IsNullOrWhiteSpace(existing.HeatNumber) ? existing.HeatNumber : lot.HeatNumber;
                            lot.DiameterMm = existing.DiameterMm;
                            lot.CutLengthMm = existing.LengthMm;
                            lot.UpdatedBy = receipt.UpdatedBy ?? 1;
                            lot.UpdatedOn = DateTime.Now;

                            var stock = await _context.StockBalance.FirstOrDefaultAsync(sb => sb.RawMaterialLotId == lot.Id && !sb.IsDelete, cancellationToken);
                            if (stock != null)
                            {
                                stock.ItemId = existing.ItemId;
                                stock.WarehouseId = existing.WarehouseId ?? stock.WarehouseId;
                                stock.WarehouseLocationId = existing.WarehouseLocationId;
                                stock.Quantity = existing.ReceivedQuantity;
                                stock.WeightKg = existing.ReceivedWeightKg ?? 0;
                                stock.UomId = existing.UomId;
                                stock.UpdatedBy = receipt.UpdatedBy ?? 1;
                                stock.UpdatedOn = DateTime.Now;
                            }
                        }
                    }
                    existing.UpdatedBy = receipt.UpdatedBy;
                    existing.UpdatedOn = DateTime.Now;
                }
            }
            else if (!itemDto.IsDelete)
            {
                var newItem = new GoodsReceiptItem
                {
                    GoodsReceiptId = receipt.Id,
                    LineNo = ++maxLineNo,
                    ItemId = itemDto.ItemId,
                    AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                    ReceivedQuantity = itemDto.ReceivedQuantity,
                    UomId = itemDto.UomId,
                    ReceivedWeightKg = itemDto.ReceivedWeightKg,
                    HeatNumber = itemDto.HeatNumber?.Trim(),
                    DiameterMm = itemDto.DiameterMm,
                    LengthMm = itemDto.LengthMm,
                    WarehouseId = itemDto.WarehouseId > 0 ? itemDto.WarehouseId : null,
                    WarehouseLocationId = itemDto.WarehouseLocationId > 0 ? itemDto.WarehouseLocationId : null,
                    DieId = itemDto.DieId > 0 ? itemDto.DieId : null,
                    Remarks = itemDto.Remarks?.Trim(),
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = receipt.UpdatedBy ?? 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = receipt.UpdatedBy ?? 1,
                    UpdatedOn = DateTime.Now
                };
                _context.GoodsReceiptItem.Add(newItem);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.GoodsReceipt,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.GoodsReceipt,
            receipt.Id, receipt.GoodsReceiptNo, previousRemark, receipt.Remarks,
            receipt.BranchId, receipt.PlantId, receipt.UpdatedBy ?? 1,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result.Success("Goods receipt updated successfully.");
    }
}

