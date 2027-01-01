using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;

public class CreateTechnicalFeasibilityReviewCommand : IRequest<Result<int>>
{
    public CreateTechnicalFeasibilityReviewDto Dto { get; set; } = new();

    public CreateTechnicalFeasibilityReviewCommand() { }
    public CreateTechnicalFeasibilityReviewCommand(CreateTechnicalFeasibilityReviewDto dto) => Dto = dto;
}

public class CreateTechnicalFeasibilityReviewCommandHandler : IRequestHandler<CreateTechnicalFeasibilityReviewCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateTechnicalFeasibilityReviewCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateTechnicalFeasibilityReviewCommand request, CancellationToken cancellationToken)
    {
        var orderItem = await _context.SalesOrderItem
            .FirstOrDefaultAsync(i => i.Id == request.Dto.SalesOrderItemId && !i.IsDelete, cancellationToken);
        if (orderItem == null)
            return Result<int>.Failure("Sales order line not found.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null || plant.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected plant does not belong to the selected branch.");

        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Dto.ReviewedByEmployeeId && !u.IsDelete, cancellationToken);
        if (user == null)
            return Result<int>.Failure("Reviewing engineer/user not found.");

        if (user.BranchId.HasValue && user.BranchId.Value != request.Dto.BranchId && !user.IsGlobal)
            return Result<int>.Failure("Reviewing user does not belong to the selected branch.");

        var status = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Dto.StatusId && s.StatusGroup == "TECHNICAL_REVIEW" && !s.IsDelete, cancellationToken);
        if (status == null)
            return Result<int>.Failure("Selected status is invalid for technical review.");

        var reviewNoExists = await _context.TechnicalFeasibilityReview
            .AnyAsync(r => r.BranchId == request.Dto.BranchId &&
                           r.ReviewNo.ToLower() == request.Dto.ReviewNo.Trim().ToLower() &&
                           !r.IsDelete, cancellationToken);
        if (reviewNoExists)
            return Result<int>.Failure("A review with this review number already exists for the branch.");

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
                return Result<int>.Failure("An inactive review cannot approve a sales order line.");
            int effectiveProfileId = (request.Dto.ConfirmedProfileId.HasValue && request.Dto.ConfirmedProfileId.Value > 0)
                ? request.Dto.ConfirmedProfileId.Value
                : (orderItem.ProfileId ?? 0);

            if (effectiveProfileId <= 0 || request.Dto.NewCustomProfileRequired)
            {
                return Result<int>.Failure("Cannot give final PASS approval: A confirmed catalog profile section must be assigned.");
            }

            if (!request.Dto.RequiredAlloyId.HasValue || request.Dto.RequiredAlloyId.Value <= 0)
                return Result<int>.Failure("An approved alloy must be selected for a PASS technical review.");

            if (!request.Dto.RequiredTemperId.HasValue || request.Dto.RequiredTemperId.Value <= 0)
                return Result<int>.Failure("An approved temper must be selected for a PASS technical review.");

            if (!request.Dto.RequiredDieId.HasValue || request.Dto.RequiredDieId.Value <= 0)
            {
                return Result<int>.Failure("A qualified die must be selected for a PASS review. If a custom die was requested, complete die machining and press trial qualification first.");
            }

            var selectedDie = await _context.DieMaster.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == request.Dto.RequiredDieId.Value && !d.IsDelete, cancellationToken);
            if (selectedDie == null || !selectedDie.IsActive || selectedDie.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected extrusion die does not belong to the selected branch.");

            if (selectedDie.ProfileId != effectiveProfileId)
            {
                return Result<int>.Failure($"Cannot give final PASS approval: Assigned die '{selectedDie.DieCode}' does not match the confirmed profile section.");
            }

            var dieStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == selectedDie.StatusId && !s.IsDelete, cancellationToken);
            if (dieStatus == null || !string.Equals(dieStatus.StatusCode, "ACTIVE", StringComparison.OrdinalIgnoreCase))
            {
                return Result<int>.Failure($"Cannot give final PASS approval: Assigned die '{selectedDie.DieCode}' has status '{dieStatus?.StatusName ?? "Not Active"}'. Press trial must PASS before final technical sign-off.");
            }

            // Verify an APPROVED BOM is selected and matches the confirmed profile
            if (!request.Dto.RequiredBOMId.HasValue || request.Dto.RequiredBOMId.Value <= 0)
            {
                return Result<int>.Failure("Cannot give final PASS approval: An Approved Bill of Materials (BOM) must be created and selected for this profile.");
            }

            var selectedBOM = await _context.BillOfMaterial.AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == request.Dto.RequiredBOMId.Value && !b.IsDelete, cancellationToken);
            if (selectedBOM == null || !selectedBOM.IsActive || selectedBOM.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected Bill of Materials (BOM) does not belong to the selected branch.");

            if (selectedBOM.ProfileId != effectiveProfileId)
            {
                return Result<int>.Failure($"Cannot give final PASS approval: Assigned BOM '{selectedBOM.BOMCode}' does not match the confirmed profile section.");
            }

            var bomStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == selectedBOM.StatusId && !s.IsDelete, cancellationToken);
            bool isBomApproved = bomStatus != null && 
                (string.Equals(bomStatus.StatusCode, "APPROVED", StringComparison.OrdinalIgnoreCase) || 
                 string.Equals(bomStatus.StatusCode, "BOM_APPROVED", StringComparison.OrdinalIgnoreCase));
            if (!isBomApproved)
            {
                return Result<int>.Failure($"Cannot give final PASS approval: Selected BOM '{selectedBOM.BOMCode}' is currently '{bomStatus?.StatusName ?? "Draft"}'. The BOM must be approved by engineering methods/costing.");
            }
            if (!await _context.StatusMaster.AnyAsync(s => s.StatusGroup == "PRODUCTION_ORDER" &&
                (s.StatusCode == "PENDING" || s.StatusCode == "DRAFT") && !s.IsDelete && s.IsActive &&
                (s.BranchId == request.Dto.BranchId || s.BranchId == 1 || s.BranchId == null), cancellationToken))
                return Result<int>.Failure("Configure an active Pending or Draft production order status before approval.");
        }
        else if (statusCodeUpper == "TR_CONDITIONAL" || statusCodeUpper == "CONDITIONAL")
        {
            if (string.IsNullOrWhiteSpace(request.Dto.Remarks) && string.IsNullOrWhiteSpace(request.Dto.TechnicalReport))
                return Result<int>.Failure("Conditions or follow-up actions must be clearly documented in the remarks or report for a CONDITIONAL review.");
        }

        var review = new Domain.Entities.Core.TechnicalFeasibilityReview
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            SalesOrderItemId = request.Dto.SalesOrderItemId,
            ReviewNo = request.Dto.ReviewNo.Trim().ToUpper(),
            ReviewedByEmployeeId = request.Dto.ReviewedByEmployeeId,
            ReviewDate = request.Dto.ReviewDate,
            StatusId = request.Dto.StatusId,
            TechnicalReport = string.IsNullOrWhiteSpace(request.Dto.TechnicalReport) ? null : request.Dto.TechnicalReport.Trim(),
            RequiredAlloyId = request.Dto.RequiredAlloyId > 0 ? request.Dto.RequiredAlloyId : null,
            RequiredTemperId = request.Dto.RequiredTemperId > 0 ? request.Dto.RequiredTemperId : null,
            RequiredDieId = request.Dto.RequiredDieId > 0 ? request.Dto.RequiredDieId : null,
            RequiredBOMId = request.Dto.RequiredBOMId > 0 ? request.Dto.RequiredBOMId : null,
            RequiredProcessRouteId = request.Dto.RequiredProcessRouteId > 0 ? request.Dto.RequiredProcessRouteId : null,
            RequiredFinishMasterId = request.Dto.RequiredFinishMasterId > 0 ? request.Dto.RequiredFinishMasterId : null,
            NewCustomProfileRequired = request.Dto.NewCustomProfileRequired,
            NewCustomDieRequired = request.Dto.NewCustomDieRequired,
            Remarks = string.IsNullOrWhiteSpace(request.Dto.Remarks) ? null : request.Dto.Remarks.Trim(),
            ReportDocumentPath = string.IsNullOrWhiteSpace(request.Dto.ReportDocumentPath) ? null : request.Dto.ReportDocumentPath.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.TechnicalFeasibilityReview.Add(review);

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
        else if (request.Dto.NewCustomProfileRequired)
        {
            orderItem.ProfileId = null;
            orderItem.UpdatedOn = DateTime.Now;
        }

        // Save review first to generate database Identity review.Id before child blueprint references it
        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.TechnicalFeasibilityReview,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.TechnicalFeasibilityReview,
            review.Id, review.ReviewNo, null, review.Remarks,
            review.BranchId, review.PlantId, review.CreatedBy,
            statusCodeUpper is "TR_FAIL" or "FAIL"
                ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection
                : statusCodeUpper is "TR_PASS" or "PASS"
                    ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Approval
                    : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General,
            cancellationToken);

        // Auto-generate Die Blueprint & Auto-Commission DieMaster in TRIAL status (leaving RequiredDieId unselected for manual choice)
        if (review.IsActive && (request.Dto.NewCustomDieRequired || request.Dto.NewCustomProfileRequired))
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
                request.Dto.CreatedBy,
                cancellationToken,
                _docNoGenerator);
        }

        if (targetItemStatusCode == "FEASIBILITY_APPROVED")
        {
            await TechnicalFeasibilityToolingHelper.EnsurePendingProductionOrderAsync(
                _context,
                review,
                orderItem,
                request.Dto.CreatedBy,
                cancellationToken,
                _docNoGenerator);
        }

        return Result<int>.Success(review.Id, "Technical feasibility review created successfully.");
    }
}
