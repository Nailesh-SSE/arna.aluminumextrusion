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

public class CreateGoodsReceiptCommand : IRequest<Result<int>>
{
    public CreateGoodsReceiptDto Dto { get; set; } = new();

    public CreateGoodsReceiptCommand() { }
    public CreateGoodsReceiptCommand(CreateGoodsReceiptDto dto) => Dto = dto;
}

public class CreateGoodsReceiptCommandHandler : IRequestHandler<CreateGoodsReceiptCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateGoodsReceiptCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null)
            return Result<int>.Failure("Selected plant does not exist.");

        var supplier = await _context.Supplier.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.SupplierId && !s.IsDelete, cancellationToken);
        if (supplier == null)
            return Result<int>.Failure("Selected supplier does not exist.");

        if (string.IsNullOrWhiteSpace(request.Dto.GoodsReceiptNo))
        {
            if (_docNoGenerator != null)
            {
                request.Dto.GoodsReceiptNo = await _docNoGenerator.NextAsync(request.Dto.BranchId, request.Dto.PlantId, "GRN", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
            }
            else
            {
                var count = await _context.GoodsReceipt.CountAsync(g => g.BranchId == request.Dto.BranchId && g.PlantId == request.Dto.PlantId, cancellationToken);
                request.Dto.GoodsReceiptNo = $"GRN-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";
            }
        }

        var exists = await _context.GoodsReceipt
            .AnyAsync(g => g.BranchId == request.Dto.BranchId &&
                           g.PlantId == request.Dto.PlantId &&
                           g.GoodsReceiptNo.ToLower() == request.Dto.GoodsReceiptNo.Trim().ToLower() &&
                           !g.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A goods receipt with this number already exists.");

        if (request.Dto.Items == null || !request.Dto.Items.Any())
            return Result<int>.Failure("Goods receipt must contain at least one item line.");

        var itemIds = request.Dto.Items.Select(i => i.ItemId).Distinct().ToList();
        var itemMasters = await _context.ItemMaster.AsNoTracking()
            .Where(it => itemIds.Contains(it.Id) && !it.IsDelete)
            .ToDictionaryAsync(it => it.Id, cancellationToken);

        foreach (var (itemDto, idx) in request.Dto.Items.Select((x, i) => (x, i + 1)))
        {
            if (itemMasters.TryGetValue(itemDto.ItemId, out var itm))
            {
                var itemType = (itm.ItemType ?? "RAW_MATERIAL").ToUpperInvariant();
                if (itemType == "DIE" && (!itemDto.DieId.HasValue || itemDto.DieId.Value <= 0))
                    return Result<int>.Failure($"Line {idx}: Please select the DieMaster record for DIE item '{itm.ItemName}'.");
            }
        }

        var receipt = new Domain.Entities.Core.GoodsReceipt
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            GoodsReceiptNo = request.Dto.GoodsReceiptNo.Trim().ToUpper(),
            SupplierId = request.Dto.SupplierId,
            ReceiptDateTime = request.Dto.ReceiptDateTime,
            PackingSlipNo = request.Dto.PackingSlipNo?.Trim(),
            VehicleNumber = request.Dto.VehicleNumber?.Trim(),
            StatusId = request.Dto.StatusId,
            ReceivedByUserId = request.Dto.ReceivedByUserId > 0 ? request.Dto.ReceivedByUserId : null,
            Remarks = request.Dto.Remarks?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.GoodsReceipt.Add(receipt);
        await _context.SaveChangesAsync(cancellationToken);

        int lineNo = 1;
        foreach (var itemDto in request.Dto.Items)
        {
            var item = new GoodsReceiptItem
            {
                GoodsReceiptId = receipt.Id,
                LineNo = lineNo++,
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
                CreatedBy = receipt.CreatedBy,
                CreatedOn = DateTime.Now,
                UpdatedBy = receipt.CreatedBy,
                UpdatedOn = DateTime.Now
            };
            _context.GoodsReceiptItem.Add(item);
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.GoodsReceipt,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.GoodsReceipt,
            receipt.Id, receipt.GoodsReceiptNo, null, receipt.Remarks,
            receipt.BranchId, receipt.PlantId, receipt.CreatedBy,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result<int>.Success(receipt.Id, "Goods receipt created successfully.");
    }
}

