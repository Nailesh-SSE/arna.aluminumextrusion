using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;

public record DeleteGoodsReceiptCommand(int Id, int DeletedBy = 1) : IRequest<Result>;

public class DeleteGoodsReceiptCommandHandler : IRequestHandler<DeleteGoodsReceiptCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteGoodsReceiptCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        var receipt = await _context.GoodsReceipt
            .FirstOrDefaultAsync(g => g.Id == request.Id && !g.IsDelete, cancellationToken);

        if (receipt == null)
            return Result.Failure("Goods receipt not found.");

        var currentGrStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == receipt.StatusId && !s.IsDelete)
            .Select(s => new { s.StatusCode, s.StatusName })
            .FirstOrDefaultAsync(cancellationToken);
        if (currentGrStatus?.StatusCode is "POSTED" or "PARTIAL_POSTED" or "QA_REJECTED")
            return Result.Failure($"Cannot delete goods receipt because it is in '{currentGrStatus.StatusName}' status.");

        var itemIds = await _context.GoodsReceiptItem
            .Where(i => i.GoodsReceiptId == receipt.Id && !i.IsDelete)
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);

        var lots = await _context.RawMaterialLot
            .Where(l => l.GoodsReceiptItemId.HasValue && itemIds.Contains(l.GoodsReceiptItemId.Value) && !l.IsDelete)
            .ToListAsync(cancellationToken);

        var lotIds = lots.Select(l => l.Id).ToList();

        var hasIssued = await _context.MaterialIssueItem
            .AnyAsync(m => m.RawMaterialLotId.HasValue && lotIds.Contains(m.RawMaterialLotId.Value) && !m.IsDelete, cancellationToken);

        bool hasConsumedPieces = lots.Any(l => l.CurrentPieces < l.ReceivedPieces);

        if (hasIssued || hasConsumedPieces)
        {
            return Result.Failure("Cannot delete goods receipt because material from this receipt has already been issued to production.");
        }

        var qc = await _context.QualityCheck
            .FirstOrDefaultAsync(q => q.GoodsReceiptId == receipt.Id && !q.IsDelete, cancellationToken);
        if (qc != null)
        {
            var hasReleasedQcLines = await _context.QualityCheckItem
                .AnyAsync(qi => qi.QualityCheckId == qc.Id && qi.IsReleasedToStock && !qi.IsDelete, cancellationToken);
            var hasReturns = await _context.InwardReturn
                .AnyAsync(r => r.QualityCheckId == qc.Id && !r.IsDelete, cancellationToken);

            if (hasReleasedQcLines || hasReturns)
                return Result.Failure($"Cannot delete goods receipt because Quality Check ({qc.CheckNo}) has already released stock or generated supplier returns.");

            var qcItems = await _context.QualityCheckItem.Where(qi => qi.QualityCheckId == qc.Id && !qi.IsDelete).ToListAsync(cancellationToken);
            var qcItemIds = qcItems.Select(x => x.Id).ToList();
            var qcParams = await _context.QualityCheckParameter.Where(p => qcItemIds.Contains(p.QualityCheckItemId) && !p.IsDelete).ToListAsync(cancellationToken);
            foreach (var p in qcParams) { p.IsDelete = true; p.IsActive = false; }
            foreach (var qi in qcItems) { qi.IsDelete = true; qi.IsActive = false; }
            qc.IsDelete = true;
            qc.IsActive = false;
        }

        // Cleanly soft delete unconsumed lots & associated stock balances
        foreach (var lot in lots)
        {
            lot.IsDelete = true;
            lot.IsActive = false;
            lot.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
            lot.UpdatedOn = DateTime.Now;

            var stock = await _context.StockBalance
                .FirstOrDefaultAsync(sb => sb.RawMaterialLotId == lot.Id && !sb.IsDelete, cancellationToken);
            if (stock != null)
            {
                stock.IsDelete = true;
                stock.IsActive = false;
                stock.UpdatedBy = lot.UpdatedBy;
                stock.UpdatedOn = DateTime.Now;
            }
        }

        receipt.IsDelete = true;
        receipt.IsActive = false;
        receipt.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        receipt.UpdatedOn = DateTime.Now;

        var items = await _context.GoodsReceiptItem
            .Where(i => i.GoodsReceiptId == receipt.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.IsDelete = true;
            item.IsActive = false;
            item.UpdatedBy = receipt.UpdatedBy;
            item.UpdatedOn = DateTime.Now;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("Goods receipt and associated unconsumed inventory lots deleted successfully.");
    }
}

