using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;

public class UpdateTechnicalFeasibilityReviewCommand : IRequest<Result>
{
    public UpdateTechnicalFeasibilityReviewDto Dto { get; set; } = new();

    public UpdateTechnicalFeasibilityReviewCommand() { }
    public UpdateTechnicalFeasibilityReviewCommand(UpdateTechnicalFeasibilityReviewDto dto) => Dto = dto;
}

public class UpdateTechnicalFeasibilityReviewCommandHandler : IRequestHandler<UpdateTechnicalFeasibilityReviewCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IWorkflowGuardService? _guardService;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public UpdateTechnicalFeasibilityReviewCommandHandler(IApplicationDbContext context, IWorkflowGuardService? guardService = null, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _guardService = guardService;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result> Handle(UpdateTechnicalFeasibilityReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _context.TechnicalFeasibilityReview
            .FirstOrDefaultAsync(r => r.Id == request.Dto.Id && !r.IsDelete, cancellationToken);

        if (review == null)
            return Result.Failure("Technical review not found.");

        if (_guardService != null)
        {
            var cap = await _guardService.GetTechnicalReviewCapabilityAsync(review.Id, cancellationToken);
            if (!cap.CanEdit)
                return Result.Failure(cap.ActionLockReason ?? $"Cannot edit Technical Review '{review.ReviewNo}'.");
        }

        var poExists = await _context.ProductionOrderItem.AsNoTracking()
            .AnyAsync(p => p.TechnicalFeasibilityReviewId == review.Id && !p.IsDelete, cancellationToken);
        if (poExists)
            return Result.Failure($"Cannot edit Technical Review '{review.ReviewNo}' because a Production Order has already been generated from it.");

        var orderItem = await _context.SalesOrderItem
            .FirstOrDefaultAsync(i => i.Id == request.Dto.SalesOrderItemId && !i.IsDelete, cancellationToken);
        if (orderItem == null)
            return Result.Failure("Sales order line not found.");

        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Dto.ReviewedByEmployeeId && !u.IsDelete, cancellationToken);
        if (user == null)
            return Result.Failure("Reviewing engineer/user not found.");

        if (user.BranchId.HasValue && user.BranchId.Value != request.Dto.BranchId && !user.IsGlobal)
            return Result.Failure("Reviewing user does not belong to the selected branch.");

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && s.StatusGroup == "TECHNICAL_REVIEW" && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result.Failure("Selected status is invalid for technical review.");

        // Check if linked tooling blueprint is completed/released to preparation, or preparation has begun
        var isToolingLocked = await _context.DieBluePrints.AsNoTracking()
            .AnyAsync(b => b.TechnicalFeasibilityReviewId == review.Id && !b.IsDelete &&
                           (b.HasReadyForPreparation ||
                            _context.StatusMaster.Any(s => s.Id == b.StatusId && (s.StatusCode == "COMPLETED" || s.StatusCode == "APPROVED"))),
                      cancellationToken);

        if (!isToolingLocked)
        {
            isToolingLocked = await _context.DiePreparation.AsNoTracking()
                .AnyAsync(dp => !dp.IsDelete && _context.DieBluePrints.Any(b => b.TechnicalFeasibilityReviewId == review.Id && !b.IsDelete && b.BranchId == dp.BranchId &&
                    ((b.DieId.HasValue && b.DieId.Value > 0 && b.DieId == dp.DieId) ||
                     (!string.IsNullOrWhiteSpace(b.DevelopmentNo) && dp.ProofReference == b.DevelopmentNo))), cancellationToken);
        }

        var previousRemark = review.Remarks;
        if (isToolingLocked)
        {
            if (review.IsActive != request.Dto.IsActive)
                return Result.Failure("The active flag is locked once tooling has started.");
            request.Dto.RequiredAlloyId ??= review.RequiredAlloyId;
            request.Dto.RequiredTemperId ??= review.RequiredTemperId;
        }

        var reviewNoExists = await _context.TechnicalFeasibilityReview
            .AnyAsync(r => r.BranchId == request.Dto.BranchId &&
                           r.Id != request.Dto.Id &&
                           r.ReviewNo.ToLower() == request.Dto.ReviewNo.Trim().ToLower() &&
                           !r.IsDelete, cancellationToken);
        if (reviewNoExists)
            return Result.Failure("A review with this review number already exists for the branch.");

        // Normalize custom profile & custom die flags
        if (request.Dto.NewCustomProfileRequired)
        {
            request.Dto.NewCustomDieRequired = true;
            if (!request.Dto.ConfirmedProfileId.HasValue || request.Dto.ConfirmedProfileId.Value <= 0)
            {
                request.Dto.ConfirmedProfileId = null;
            }
        }

        // Decision validation
        var statusCodeUpper = status.StatusCode.ToUpper();
        if (statusCodeUpper == "TR_PASS" || statusCodeUpper == "PASS")
        {
            if (!request.Dto.IsActive)
                return Result.Failure("An inactive review cannot approve a sales order line.");
            int effectiveProfileId = (request.Dto.ConfirmedProfileId.HasValue && request.Dto.ConfirmedProfileId.Value > 0)
                ? request.Dto.ConfirmedProfileId.Value
                : (orderItem.ProfileId ?? 0);

            if (effectiveProfileId <= 0 || request.Dto.NewCustomProfileRequired)
            {
                return Result.Failure("Cannot give final PASS approval: A confirmed catalog profile section must be assigned.");
            }

            if (!request.Dto.RequiredAlloyId.HasValue || request.Dto.RequiredAlloyId.Value <= 0)
                return Result.Failure("An approved alloy must be selected for a PASS technical review.");

            if (!request.Dto.RequiredTemperId.HasValue || request.Dto.RequiredTemperId.Value <= 0)
                return Result.Failure("An approved temper must be selected for a PASS technical review.");

            if (!request.Dto.RequiredDieId.HasValue || request.Dto.RequiredDieId.Value <= 0)
            {
                return Result.Failure("A qualified die must be selected for a PASS review. If a custom die was requested, complete die machining and press trial qualification first.");
            }

            // Verify the selected die is ACTIVE and matches the confirmed profile
            var selectedDie = await _context.DieMaster.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == request.Dto.RequiredDieId.Value && !d.IsDelete, cancellationToken);
            if (selectedDie == null || !selectedDie.IsActive || selectedDie.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected extrusion die does not belong to the selected branch.");

            if (selectedDie.ProfileId != effectiveProfileId)
            {
                return Result.Failure($"Cannot give final PASS approval: Assigned die '{selectedDie.DieCode}' does not match the confirmed profile section.");
            }

            var dieStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == selectedDie.StatusId && !s.IsDelete, cancellationToken);
            if (dieStatus == null || !string.Equals(dieStatus.StatusCode, "ACTIVE", StringComparison.OrdinalIgnoreCase))
            {
                return Result.Failure($"Cannot give final PASS approval: Assigned die '{selectedDie.DieCode}' has status '{dieStatus?.StatusName ?? "Not Active"}'. Press trial must PASS before final technical sign-off.");
            }

            // Verify an APPROVED BOM is selected and matches the confirmed profile
            if (!request.Dto.RequiredBOMId.HasValue || request.Dto.RequiredBOMId.Value <= 0)
            {
                return Result.Failure("Cannot give final PASS approval: An Approved Bill of Materials (BOM) must be created and selected for this profile.");
            }

            var selectedBOM = await _context.BillOfMaterial.AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == request.Dto.RequiredBOMId.Value && !b.IsDelete, cancellationToken);
            if (selectedBOM == null || !selectedBOM.IsActive || selectedBOM.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected Bill of Materials (BOM) does not belong to the selected branch.");

            if (selectedBOM.ProfileId != effectiveProfileId)
            {
                return Result.Failure($"Cannot give final PASS approval: Assigned BOM '{selectedBOM.BOMCode}' does not match the confirmed profile section.");
            }

            var bomStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == selectedBOM.StatusId && !s.IsDelete, cancellationToken);
            bool isBomApproved = bomStatus != null && 
                (string.Equals(bomStatus.StatusCode, "APPROVED", StringComparison.OrdinalIgnoreCase) || 
                 string.Equals(bomStatus.StatusCode, "BOM_APPROVED", StringComparison.OrdinalIgnoreCase));
            if (!isBomApproved)
            {
                return Result.Failure($"Cannot give final PASS approval: Selected BOM '{selectedBOM.BOMCode}' is currently '{bomStatus?.StatusName ?? "Draft"}'. The BOM must be approved by engineering methods/costing.");
            }
            if (!await _context.StatusMaster.AnyAsync(s => s.StatusGroup == "PRODUCTION_ORDER" &&
                (s.StatusCode == "PENDING" || s.StatusCode == "DRAFT") && !s.IsDelete && s.IsActive &&
                (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken))
                return Result.Failure("Configure an active Pending or Draft production order status before approval.");
        }
        else if (statusCodeUpper == "TR_CONDITIONAL" || statusCodeUpper == "CONDITIONAL")
        {
            if (string.IsNullOrWhiteSpace(request.Dto.Remarks) && string.IsNullOrWhiteSpace(request.Dto.TechnicalReport))
                return Result.Failure("Conditions or follow-up actions must be clearly documented in the remarks or report for a CONDITIONAL review.");
        }

        if (isToolingLocked)
        {
            // Tooling has been released to toolroom preparation. Technical baseline is locked.
            // Only update Allowed Sign-off Fields: RequiredDieId, RequiredBOMId, StatusId, Remarks, UpdatedBy, UpdatedOn
            review.RequiredDieId = request.Dto.RequiredDieId > 0 ? request.Dto.RequiredDieId : null;
            review.RequiredBOMId = request.Dto.RequiredBOMId > 0 ? request.Dto.RequiredBOMId : null;
            review.StatusId = request.Dto.StatusId;
            if (!string.IsNullOrWhiteSpace(request.Dto.Remarks))
            {
                review.Remarks = request.Dto.Remarks.Trim();
            }
            review.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            review.UpdatedOn = DateTime.Now;
        }
        else
        {
            review.BranchId = request.Dto.BranchId;
            review.PlantId = request.Dto.PlantId;
            review.SalesOrderItemId = request.Dto.SalesOrderItemId;
            review.ReviewNo = request.Dto.ReviewNo.Trim().ToUpper();
            // Reviewing Engineer is locked once assigned to prevent tampering with review ownership
            if (review.ReviewedByEmployeeId <= 0 && request.Dto.ReviewedByEmployeeId > 0)
            {
                review.ReviewedByEmployeeId = request.Dto.ReviewedByEmployeeId;
            }
            review.ReviewDate = request.Dto.ReviewDate;
            review.StatusId = request.Dto.StatusId;
            review.TechnicalReport = string.IsNullOrWhiteSpace(request.Dto.TechnicalReport) ? null : request.Dto.TechnicalReport.Trim();
            review.RequiredAlloyId = request.Dto.RequiredAlloyId > 0 ? request.Dto.RequiredAlloyId : null;
            review.RequiredTemperId = request.Dto.RequiredTemperId > 0 ? request.Dto.RequiredTemperId : null;
            review.RequiredDieId = request.Dto.RequiredDieId > 0 ? request.Dto.RequiredDieId : null;
            review.RequiredBOMId = request.Dto.RequiredBOMId > 0 ? request.Dto.RequiredBOMId : null;
            review.RequiredProcessRouteId = request.Dto.RequiredProcessRouteId > 0 ? request.Dto.RequiredProcessRouteId : null;
            review.RequiredFinishMasterId = request.Dto.RequiredFinishMasterId > 0 ? request.Dto.RequiredFinishMasterId : null;
            review.NewCustomProfileRequired = request.Dto.NewCustomProfileRequired;
            review.NewCustomDieRequired = request.Dto.NewCustomDieRequired;
            review.Remarks = string.IsNullOrWhiteSpace(request.Dto.Remarks) ? null : request.Dto.Remarks.Trim();
            review.ReportDocumentPath = string.IsNullOrWhiteSpace(request.Dto.ReportDocumentPath) ? null : request.Dto.ReportDocumentPath.Trim();
            review.IsActive = request.Dto.IsActive;
            review.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            review.UpdatedOn = DateTime.Now;
        }

        // Update SalesOrderItem status based on review decision
        var revCode = status.StatusCode.ToUpper();
        string targetItemStatusCode = revCode switch
        {
            "TR_PASS" or "PASS" => "FEASIBILITY_APPROVED",
            "TR_FAIL" or "FAIL" => "CANCELLED",
            _ => "PENDING_REVIEW"
        };

        var targetItemStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.StatusGroup == "ORDER_ITEM" && 
                                     (s.StatusCode == targetItemStatusCode || 
                                      (targetItemStatusCode == "FEASIBILITY_APPROVED" && s.StatusCode == "ITEM_TECH_APPROVED") ||
                                      (targetItemStatusCode == "PENDING_REVIEW" && s.StatusCode == "ITEM_PENDING_TECH_REVIEW")) && 
                                     !s.IsDelete, cancellationToken);

        if (targetItemStatus != null)
        {
            orderItem.StatusId = targetItemStatus.Id;
            orderItem.UpdatedOn = DateTime.Now;
        }

        // Synchronize confirmed profile back to sales order line
        if (request.Dto.ConfirmedProfileId.HasValue && request.Dto.ConfirmedProfileId.Value > 0)
        {
            orderItem.ProfileId = request.Dto.ConfirmedProfileId.Value;
            orderItem.UpdatedOn = DateTime.Now;
        }
        else if (request.Dto.NewCustomProfileRequired && !isToolingLocked)
        {
            orderItem.ProfileId = null;
            orderItem.UpdatedOn = DateTime.Now;
        }

        // Auto-generate Die Blueprint & Auto-Commission DieMaster in TRIAL status (leaving RequiredDieId untouched for manual selection)
        if (review.IsActive && !isToolingLocked && (request.Dto.NewCustomDieRequired || request.Dto.NewCustomProfileRequired))
        {
            int profileIdToUse = (request.Dto.ConfirmedProfileId.HasValue && request.Dto.ConfirmedProfileId.Value > 0)
                ? request.Dto.ConfirmedProfileId.Value
                : (orderItem.ProfileId ?? 0);

            await TechnicalFeasibilityToolingHelper.EnsureBlueprintAndTrialDieAsync(
                _context,
                review,
                orderItem,
                profileIdToUse,
                request.Dto.RequiredDieId.HasValue && request.Dto.RequiredDieId.Value > 0,
                request.Dto.UpdatedBy,
                cancellationToken,
                _docNoGenerator);
        }

        // If technical review passed, auto-create ProductionOrder in Pending status and advance SO if all lines approved
        if (review.IsActive && targetItemStatusCode == "FEASIBILITY_APPROVED")
        {
            await TechnicalFeasibilityToolingHelper.EnsurePendingProductionOrderAsync(
                _context,
                review,
                orderItem,
                request.Dto.UpdatedBy,
                cancellationToken,
                _docNoGenerator);

            var otherItems = await _context.SalesOrderItem
                .Where(i => i.SalesOrderId == orderItem.SalesOrderId && i.Id != orderItem.Id && !i.IsDelete)
                .ToListAsync(cancellationToken);

            var approvedStatusIds = await _context.StatusMaster.AsNoTracking()
                .Where(s => s.StatusGroup == "ORDER_ITEM" && (s.StatusCode == "FEASIBILITY_APPROVED" || s.StatusCode == "ITEM_TECH_APPROVED") && !s.IsDelete)
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            bool allApproved = !otherItems.Any() || otherItems.All(i => approvedStatusIds.Contains(i.StatusId));
            if (allApproved)
            {
                var parentSo = await _context.SalesOrder
                    .FirstOrDefaultAsync(s => s.Id == orderItem.SalesOrderId && !s.IsDelete, cancellationToken);
                if (parentSo != null)
                {
                    var confirmedStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => (s.BranchId == parentSo.BranchId || s.BranchId == null) && s.StatusGroup == "SALES_ORDER" && s.StatusCode == "CONFIRMED" && !s.IsDelete && s.IsActive, cancellationToken);
                    if (confirmedStatus != null && parentSo.StatusId != confirmedStatus.Id)
                    {
                        var draftStatus = await _context.StatusMaster.AsNoTracking()
                            .FirstOrDefaultAsync(s => (s.BranchId == parentSo.BranchId || s.BranchId == null) && s.StatusGroup == "SALES_ORDER" && s.StatusCode == "DRAFT" && !s.IsDelete && s.IsActive, cancellationToken);
                        if (draftStatus != null && parentSo.StatusId == draftStatus.Id)
                        {
                            parentSo.StatusId = confirmedStatus.Id;
                            parentSo.UpdatedOn = DateTime.Now;
                        }
                    }
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.TechnicalFeasibilityReview,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.TechnicalFeasibilityReview,
            review.Id, review.ReviewNo, previousRemark, review.Remarks,
            review.BranchId, review.PlantId, review.UpdatedBy ?? 1,
            statusCodeUpper is "TR_FAIL" or "FAIL"
                ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection
                : statusCodeUpper is "TR_PASS" or "PASS"
                    ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Approval
                    : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General,
            cancellationToken);

        return Result.Success("Technical review updated successfully.");
    }
}
