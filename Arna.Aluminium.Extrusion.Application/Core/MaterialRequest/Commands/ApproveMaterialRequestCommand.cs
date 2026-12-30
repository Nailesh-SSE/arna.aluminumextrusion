using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class ApproveMaterialRequestCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public ApproveMaterialRequestCommand(int id, int userId)
    {
        Id = id;
        UserId = userId;
    }
}

public class ApproveMaterialRequestCommandHandler : IRequestHandler<ApproveMaterialRequestCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IMaterialWorkflowService? _materialWorkflow;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public ApproveMaterialRequestCommandHandler(IApplicationDbContext context, IMaterialWorkflowService? materialWorkflow = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _materialWorkflow = materialWorkflow;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(ApproveMaterialRequestCommand request, CancellationToken cancellationToken)
    {
        return await _context.ExecuteInTransactionAsync(async ct =>
        {
            var entity = await _context.MaterialRequest
                .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDelete, ct);

            if (entity == null)
                return Result.Failure("Material request not found.");

            var reqStatuses = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "MATERIAL_REQUEST" && !s.IsDelete && s.IsActive)
                .OrderByDescending(s => s.BranchId == entity.BranchId)
                .ToListAsync(ct);

            var approvedStatus = reqStatuses.FirstOrDefault(s => s.StatusCode == "APPROVED");
            if (approvedStatus == null)
                return Result.Failure("Status 'APPROVED' for Material Request is not configured in StatusMaster.");

            var currentStatusCode = reqStatuses.FirstOrDefault(s => s.Id == entity.StatusId)?.StatusCode;
            if (currentStatusCode == "APPROVED")
                return Result.Failure($"Material Request '{entity.RequestNo}' is already approved.");

            if (currentStatusCode is "COMPLETED" or "ISSUED")
                return Result.Failure($"Material Request '{entity.RequestNo}' has already been fulfilled/issued.");

            if (currentStatusCode == "CANCELLED")
                return Result.Failure($"Cannot approve a cancelled Material Request '{entity.RequestNo}'.");

            // Verify that stock is reserved for this request before approval
            var reqItems = await _context.MaterialRequestItem.AsNoTracking()
                .Where(i => i.MaterialRequestId == entity.Id && !i.IsDelete && i.IsActive)
                .ToListAsync(ct);

            if (!reqItems.Any())
                return Result.Failure("Material request contains no line items.");

            var itemIds = reqItems.Select(i => i.Id).ToList();
            decimal totalRequired = reqItems.Sum(i => i.RequestedQuantity ?? i.RequestedWeight ?? 0m);

            var reservedResStatusIds = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "MATERIAL_RESERVATION" && s.StatusCode == "RESERVED" && !s.IsDelete && s.IsActive)
                .Select(s => s.Id)
                .ToListAsync(ct);

            var reservations = await _context.MaterialReservation.AsNoTracking()
                .Where(r => itemIds.Contains(r.MaterialRequestItemId) &&
                            (reservedResStatusIds.Count > 0 ? reservedResStatusIds.Contains(r.StatusId) : r.StatusId > 0) &&
                            !r.IsDelete && r.IsActive)
                .ToListAsync(ct);

            decimal totalReserved = reservations.Sum(r => r.ReservedQuantity);

            if (_materialWorkflow != null)
            {
                var validationRes = await _materialWorkflow.ValidateMaterialRequestSubmissionAsync(entity.Id, ct);
                if (!validationRes.IsSuccess)
                    return validationRes;
            }
            else
            {
                if (totalReserved <= 0m)
                {
                    return Result.Failure(
                        $"Cannot submit Material Request '{entity.RequestNo}': no stock has been reserved for this order. Please reserve available stock in Material Reservation before submitting the request.");
                }

                if (totalReserved < totalRequired)
                {
                    decimal shortage = totalRequired - totalReserved;
                    return Result.Failure($"Cannot approve Material Request '{entity.RequestNo}'. Reserved stock ({totalReserved:N1}) is less than required ({totalRequired:N1}). Shortage of {shortage:N1} must be reserved in Material Reservation before approval.");
                }
            }

            int actor = request.UserId > 0 ? request.UserId : (entity.UpdatedBy ?? 1);
            var nowUtc = DateTime.UtcNow;

            entity.StatusId = approvedStatus.Id;
            entity.UpdatedBy = actor;
            entity.UpdatedOn = nowUtc;

            // Auto-create MaterialIssue in PENDING (fallback DRAFT) status if none exists yet for this request
            bool hasExistingIssue = await _context.MaterialIssue.AsNoTracking()
                .AnyAsync(mi => mi.MaterialRequestId == entity.Id && !mi.IsDelete, ct);

            if (!hasExistingIssue)
            {
                var pendingIssueStatus = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.StatusGroup == "MATERIAL_ISSUE" && (s.StatusCode == "PENDING" || s.StatusCode == "DRAFT") && !s.IsDelete && s.IsActive && (s.BranchId == entity.BranchId || s.BranchId == 1))
                    .OrderByDescending(s => s.StatusCode == "PENDING")
                    .ThenByDescending(s => s.BranchId == entity.BranchId)
                    .FirstOrDefaultAsync(ct);

                if (pendingIssueStatus != null)
                {
                    string issueNo;
                    if (_docNoGenerator != null)
                    {
                        issueNo = await _docNoGenerator.NextAsync(entity.BranchId, entity.PlantId, "MI", nowUtc.ToString("yyyyMMdd"), 4, ct);
                    }
                    else
                    {
                        int miCount = await _context.MaterialIssue.AsNoTracking()
                            .CountAsync(m => m.BranchId == entity.BranchId && m.PlantId == entity.PlantId, ct);
                        issueNo = $"MI-{nowUtc:yyyyMMdd}-{miCount + 1:D4}";
                    }
                    var issue = new Domain.Entities.Core.MaterialIssue
                    {
                        BranchId = entity.BranchId,
                        PlantId = entity.PlantId,
                        IssueNo = issueNo,
                        MaterialRequestId = entity.Id,
                        ProductionOrderId = entity.ProductionOrderId,
                        IssuedByUserId = actor,
                        IssueDateTime = nowUtc,
                        StatusId = pendingIssueStatus.Id,
                        Remarks = $"Auto-generated from approved Material Request {entity.RequestNo}",
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = actor,
                        CreatedOn = nowUtc,
                        UpdatedBy = actor,
                        UpdatedOn = nowUtc
                    };
                    _context.MaterialIssue.Add(issue);
                    await _context.SaveChangesAsync(ct);

                    int lineNo = 1;
                    var defaultWarehouseId = reservations.Select(r => r.WarehouseId).FirstOrDefault(w => w > 0);
                    if (defaultWarehouseId <= 0)
                    {
                        defaultWarehouseId = await _context.Warehouse.AsNoTracking()
                            .Where(w => w.BranchId == entity.BranchId && !w.IsDelete && w.IsActive)
                            .Select(w => w.Id)
                            .FirstOrDefaultAsync(ct);
                    }

                    foreach (var ri in reqItems)
                    {
                        var matchingRes = reservations.FirstOrDefault(r => r.MaterialRequestItemId == ri.Id);
                        _context.MaterialIssueItem.Add(new MaterialIssueItem
                        {
                            MaterialIssueId = issue.Id,
                            LineNo = lineNo++,
                            MaterialRequestItemId = ri.Id,
                            ItemId = ri.ItemId,
                            WarehouseId = matchingRes?.WarehouseId ?? defaultWarehouseId,
                            RawMaterialLotId = matchingRes?.RawMaterialLotId,
                            IssuedQuantity = ri.RequestedQuantity ?? ri.RequestedWeight ?? 0m,
                            IssuedWeightKg = ri.RequestedWeight,
                            UomId = ri.UomId,
                            IsActive = true,
                            IsDelete = false,
                            CreatedBy = actor,
                            CreatedOn = nowUtc,
                            UpdatedBy = actor,
                            UpdatedOn = nowUtc
                        });
                    }
                }
            }

            await _context.SaveChangesAsync(ct);
            return Result.Success($"Material Request '{entity.RequestNo}' approved successfully and forwarded to Material Issue.");
        }, cancellationToken);
    }
}
