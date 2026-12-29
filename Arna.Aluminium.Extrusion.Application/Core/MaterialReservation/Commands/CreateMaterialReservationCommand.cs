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

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;

public class CreateMaterialReservationCommand : IRequest<Result<int>>
{
    public CreateMaterialReservationDto Dto { get; set; } = new();

    public CreateMaterialReservationCommand() { }
    public CreateMaterialReservationCommand(CreateMaterialReservationDto dto) => Dto = dto;
}

public class CreateMaterialReservationCommandHandler : IRequestHandler<CreateMaterialReservationCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateMaterialReservationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateMaterialReservationCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.ReservedQuantity <= 0)
            return Result<int>.Failure("Reserved quantity must be greater than zero.");

        var reqItem = await _context.MaterialRequestItem
            .FirstOrDefaultAsync(m => m.Id == request.Dto.MaterialRequestItemId && !m.IsDelete, cancellationToken);
        if (reqItem == null)
            return Result<int>.Failure("Material request line item not found.");

        var warehouse = await _context.Warehouse.AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == request.Dto.WarehouseId && !w.IsDelete, cancellationToken);
        if (warehouse == null)
            return Result<int>.Failure("Selected warehouse does not exist.");

        if (request.Dto.RawMaterialLotId.HasValue && request.Dto.RawMaterialLotId.Value > 0)
        {
            var rawLot = await _context.RawMaterialLot.AsNoTracking()
                .Where(l => l.Id == request.Dto.RawMaterialLotId.Value && !l.IsDelete && l.IsActive)
                .Select(l => new { l.LotNumber, l.StatusId })
                .FirstOrDefaultAsync(cancellationToken);

            if (rawLot == null)
                return Result<int>.Failure("Selected Raw Material Lot not found or inactive.");

            var lotStatus = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.Id == rawLot.StatusId && !s.IsDelete)
                .Select(s => new { s.StatusCode, s.StatusName })
                .FirstOrDefaultAsync(cancellationToken);

            if (lotStatus?.StatusCode != "ACTIVE")
                return Result<int>.Failure($"Lot '{rawLot.LotNumber}' cannot be reserved because its status is '{lotStatus?.StatusName ?? "UNKNOWN"}'. Only ACTIVE QA-verified lots can be reserved.");
        }

        var activeLotStatusIds = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.StatusGroup == "LOT_STATUS" && s.StatusCode == "ACTIVE" && !s.IsDelete && s.IsActive)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var blockedLotIds = await _context.RawMaterialLot.AsNoTracking()
            .Where(l => l.BranchId == request.Dto.BranchId
                     && (l.IsDelete || !l.IsActive || !activeLotStatusIds.Contains(l.StatusId)))
            .Select(l => l.Id)
            .ToListAsync(cancellationToken);

        // Check stock balance
        var stockQuery = _context.StockBalance
            .Where(s => s.BranchId == request.Dto.BranchId &&
                        s.PlantId == request.Dto.PlantId &&
                        s.WarehouseId == request.Dto.WarehouseId &&
                        s.ItemId == reqItem.ItemId &&
                        !s.IsDelete && s.IsActive &&
                        (!s.RawMaterialLotId.HasValue || !blockedLotIds.Contains(s.RawMaterialLotId.Value)));

        if (request.Dto.RawMaterialLotId.HasValue && request.Dto.RawMaterialLotId.Value > 0)
            stockQuery = stockQuery.Where(s => s.RawMaterialLotId == request.Dto.RawMaterialLotId.Value);

        var stock = await stockQuery.FirstOrDefaultAsync(cancellationToken);
        if (stock == null)
            return Result<int>.Failure($"Stock not found for item in the selected warehouse.");

        var availableQty = stock.Quantity - stock.ReservedQuantity;
        if (availableQty < request.Dto.ReservedQuantity)
            return Result<int>.Failure($"Insufficient stock available for reservation. Available: {availableQty}, Requested: {request.Dto.ReservedQuantity}.");

        int statusId = request.Dto.StatusId;
        if (statusId <= 0)
        {
            var resStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.BranchId == request.Dto.BranchId && s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "RESERVED" && !s.IsDelete && s.IsActive, cancellationToken)
                ?? await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "RESERVED" && !s.IsDelete && s.IsActive, cancellationToken);
            statusId = resStatus?.Id ?? 79;
        }

        var reservation = new Domain.Entities.Core.MaterialReservation
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            MaterialRequestItemId = request.Dto.MaterialRequestItemId,
            RawMaterialLotId = request.Dto.RawMaterialLotId > 0 ? request.Dto.RawMaterialLotId : null,
            WarehouseId = request.Dto.WarehouseId,
            ReservedQuantity = request.Dto.ReservedQuantity,
            ReservedWeightKg = request.Dto.ReservedWeightKg,
            StatusId = statusId,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        // Increase reserved quantity on stock balance
        stock.ReservedQuantity += request.Dto.ReservedQuantity;
        stock.UpdatedBy = reservation.CreatedBy;
        stock.UpdatedOn = DateTime.Now;

        _context.MaterialReservation.Add(reservation);

        string successMessage = "Material reservation created successfully. Stock balance updated.";

        // Auto-Approval Bridge: Check if parent Material Request is now 100% reserved!
        var parentRequest = await _context.MaterialRequest
            .FirstOrDefaultAsync(r => r.Id == reqItem.MaterialRequestId && !r.IsDelete, cancellationToken);

        if (parentRequest != null)
        {
            var allReqItems = await _context.MaterialRequestItem
                .Where(m => m.MaterialRequestId == parentRequest.Id && !m.IsDelete && m.IsActive)
                .ToListAsync(cancellationToken);

            var allReqItemIds = allReqItems.Select(i => i.Id).ToList();

            var existingReservationsTotal = await _context.MaterialReservation
                .Where(r => allReqItemIds.Contains(r.MaterialRequestItemId) && !r.IsDelete && r.IsActive)
                .SumAsync(r => (decimal?)r.ReservedQuantity, cancellationToken) ?? 0m;

            // Grand total reserved includes existing reservations plus this new reservation
            decimal grandReserved = existingReservationsTotal + request.Dto.ReservedQuantity;
            decimal grandRequired = allReqItems.Sum(i => i.RequestedQuantity ?? i.RequestedWeight ?? 0m);

            if (grandReserved >= grandRequired && grandRequired > 0)
            {
                var approvedStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.BranchId == request.Dto.BranchId && s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "APPROVED" && !s.IsDelete && s.IsActive, cancellationToken)
                    ?? await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "APPROVED" && !s.IsDelete && s.IsActive, cancellationToken);
                if (approvedStatus != null && parentRequest.StatusId != approvedStatus.Id)
                {
                    parentRequest.StatusId = approvedStatus.Id;
                    parentRequest.UpdatedBy = reservation.CreatedBy;
                    parentRequest.UpdatedOn = DateTime.Now;
                    successMessage = $"Material reservation created. Indent '{parentRequest.RequestNo}' is now 100% reserved and automatically APPROVED for Material Issue.";
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(reservation.Id, successMessage);
    }
}
