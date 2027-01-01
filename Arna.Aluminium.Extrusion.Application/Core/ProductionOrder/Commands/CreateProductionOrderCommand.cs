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

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;

public class CreateProductionOrderCommand : IRequest<Result<int>>
{
    public CreateProductionOrderDto Dto { get; set; } = new();

    public CreateProductionOrderCommand() { }
    public CreateProductionOrderCommand(CreateProductionOrderDto dto) => Dto = dto;
}

public class CreateProductionOrderCommandHandler : IRequestHandler<CreateProductionOrderCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IStatusLookupService? _statusLookup;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateProductionOrderCommandHandler(IApplicationDbContext context, IStatusLookupService? statusLookup = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _statusLookup = statusLookup;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateProductionOrderCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var branch = await _context.Branch.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, ct);
            if (branch == null)
                return Result<int>.Failure("Selected branch does not exist.");

            var plant = await _context.Plant.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, ct);
            if (plant == null || plant.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected plant does not belong to the selected branch.");

            if (string.IsNullOrWhiteSpace(request.Dto.ProductionOrderNo))
            {
                if (_docNoGenerator != null)
                {
                    request.Dto.ProductionOrderNo = await _docNoGenerator.NextAsync(request.Dto.BranchId, request.Dto.PlantId, "PO", DateTime.UtcNow.ToString("yyyyMM"), 4, ct);
                }
                else
                {
                    var count = await _context.ProductionOrder.CountAsync(p => p.BranchId == request.Dto.BranchId, ct);
                    request.Dto.ProductionOrderNo = $"PO-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";
                }
            }

            var exists = await _context.ProductionOrder
                .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                               p.ProductionOrderNo.ToLower() == request.Dto.ProductionOrderNo.Trim().ToLower() &&
                               !p.IsDelete, ct);

            if (exists)
                return Result<int>.Failure("A production order with this number already exists.");

            if (request.Dto.Items == null || !request.Dto.Items.Any())
                return Result<int>.Failure("Production order must contain at least one item line.");

            // Ensure newly created production order starts in DRAFT status
            var statusId = request.Dto.StatusId;
            var draftStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusGroup == "PRODUCTION_ORDER" && s.StatusCode == "DRAFT" && !s.IsDelete, ct);

            var selectedStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == statusId && !s.IsDelete, ct);

            if (statusId <= 0 || selectedStatus == null || selectedStatus.StatusCode == "CANCELLED" || selectedStatus.StatusCode == "COMPLETED")
            {
                statusId = draftStatus?.Id ?? 60;
            }

            var order = new Domain.Entities.Core.ProductionOrder
            {
                BranchId = request.Dto.BranchId,
                PlantId = request.Dto.PlantId,
                ProductionOrderNo = request.Dto.ProductionOrderNo.Trim().ToUpper(),
                SalesOrderId = request.Dto.SalesOrderId > 0 ? request.Dto.SalesOrderId : null,
                OrderType = string.IsNullOrWhiteSpace(request.Dto.OrderType) ? "MAKE_TO_ORDER" : request.Dto.OrderType.Trim(),
                PlannedStartDateTime = request.Dto.PlannedStartDateTime,
                PlannedFinishDateTime = request.Dto.PlannedFinishDateTime,
                StatusId = statusId,
                ReleasedByUserId = request.Dto.ReleasedByUserId > 0 ? request.Dto.ReleasedByUserId : null,
                ReleasedOn = request.Dto.ReleasedOn,
                Remarks = string.IsNullOrWhiteSpace(request.Dto.Remarks) ? null : request.Dto.Remarks.Trim(),
                IsActive = request.Dto.IsActive,
                IsDelete = false,
                CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                CreatedOn = DateTime.Now,
                UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
                UpdatedOn = DateTime.Now
            };

            _context.ProductionOrder.Add(order);
            await _context.SaveChangesAsync(ct);

            int lineNo = 1;
            foreach (var itemDto in request.Dto.Items)
            {
                var line = new ProductionOrderItem
                {
                    ProductionOrderId = order.Id,
                    LineNo = lineNo++,
                    SalesOrderItemId = itemDto.SalesOrderItemId > 0 ? itemDto.SalesOrderItemId : null,
                    ItemId = itemDto.ItemId,
                    ProfileId = itemDto.ProfileId > 0 ? itemDto.ProfileId : null,
                    AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                    TemperId = itemDto.TemperId > 0 ? itemDto.TemperId : null,
                    RequiredLengthMm = itemDto.RequiredLengthMm,
                    PlannedQuantity = itemDto.PlannedQuantity,
                    UomId = itemDto.UomId,
                    Remarks = itemDto.Remarks?.Trim(),
                    DrawingRevision = itemDto.DrawingRevision?.Trim(),
                    ProfileRevisionNo = itemDto.ProfileRevisionNo,
                    BOMId = itemDto.BOMId > 0 ? itemDto.BOMId : null,
                    ProcessRouteId = itemDto.ProcessRouteId,
                    TechnicalFeasibilityReviewId = itemDto.TechnicalFeasibilityReviewId > 0 ? itemDto.TechnicalFeasibilityReviewId : null,
                    DieId = itemDto.DieId > 0 ? itemDto.DieId : null,
                    FinishMasterId = itemDto.FinishMasterId > 0 ? itemDto.FinishMasterId : null,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = order.CreatedBy,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = order.CreatedBy,
                    UpdatedOn = DateTime.UtcNow
                };
                _context.ProductionOrderItem.Add(line);
            }

            // Advance Sales Order status to IN_PRODUCTION if linked
            if (order.SalesOrderId.HasValue && order.SalesOrderId.Value > 0)
            {
                var so = await _context.SalesOrder
                    .FirstOrDefaultAsync(s => s.Id == order.SalesOrderId.Value && !s.IsDelete, ct);
                if (so != null)
                {
                    var inProdStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.BranchId == so.BranchId && s.StatusGroup == "SALES_ORDER" && s.StatusCode == "IN_PRODUCTION" && !s.IsDelete && s.IsActive, ct);
                    if (inProdStatus != null)
                    {
                        so.StatusId = inProdStatus.Id;
                        so.UpdatedOn = DateTime.UtcNow;
                    }
                }
            }

            await _context.SaveChangesAsync(ct);

            await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
                _context,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.ProductionOrder,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.ProductionOrder,
                order.Id, order.ProductionOrderNo, null, order.Remarks,
                order.BranchId, order.PlantId, order.CreatedBy,
                Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, ct);

            await ProductionOrderMaterialHelper.EnsurePendingMaterialRequestAndReservationAsync(
                _context, _statusLookup, order, order.CreatedBy, ct, _docNoGenerator);

            return Result<int>.Success(order.Id, "Production order created successfully.");
        }, cancellationToken);
    }
}

