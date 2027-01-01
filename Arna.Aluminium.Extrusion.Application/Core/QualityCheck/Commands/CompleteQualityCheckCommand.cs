using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Helpers;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Commands;

public record CompleteQualityCheckCommand(CompleteQualityCheckDto Dto) : IRequest<Result<QualityCheckDto>>;

public class CompleteQualityCheckCommandValidator : AbstractValidator<CompleteQualityCheckCommand>
{
    public CompleteQualityCheckCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleFor(x => x.Dto.Items).NotEmpty().WithMessage("Quality Check must contain at least one inspection line.");
        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.QualityCheckItemId).GreaterThan(0);
            item.RuleFor(i => i.SampledQuantity).GreaterThanOrEqualTo(0);
            item.RuleFor(i => i.AcceptedQuantity).GreaterThanOrEqualTo(0);
            item.RuleFor(i => i.RejectedQuantity).GreaterThanOrEqualTo(0);
        });
    }
}

public class CompleteQualityCheckCommandHandler : IRequestHandler<CompleteQualityCheckCommand, Result<QualityCheckDto>>
{
    private readonly IApplicationDbContext _context;

    public CompleteQualityCheckCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<QualityCheckDto>> Handle(CompleteQualityCheckCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var qc = await _context.QualityCheck
            .FirstOrDefaultAsync(q => q.Id == dto.Id && q.BranchId == dto.BranchId && !q.IsDelete, cancellationToken);
        if (qc == null)
            return Result<QualityCheckDto>.Failure("Quality Check record not found.");

        if (dto.PlantId > 0 && qc.PlantId != dto.PlantId)
            return Result<QualityCheckDto>.Failure("Quality Check does not belong to the selected plant.");

        var qualityStatuses = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.BranchId == qc.BranchId && s.StatusGroup == "QUALITY" && !s.IsDelete)
            .ToDictionaryAsync(s => s.StatusCode, s => s, StringComparer.OrdinalIgnoreCase, cancellationToken);

        if (!qualityStatuses.TryGetValue("PASSED", out var passedStatus) ||
            !qualityStatuses.TryGetValue("REJECTED", out var rejectedStatus))
            return Result<QualityCheckDto>.Failure("QUALITY status definitions (PASSED/REJECTED) are missing.");

        var partialStatus = qualityStatuses.GetValueOrDefault("PARTIAL_PASS") ?? passedStatus;
        var conditionalStatus = qualityStatuses.GetValueOrDefault("CONDITIONAL") ?? passedStatus;

        var currentStatus = qualityStatuses.Values.FirstOrDefault(s => s.Id == qc.StatusId);
        if (currentStatus != null && (currentStatus.StatusCode == "PASSED" || currentStatus.StatusCode == "REJECTED" || currentStatus.StatusCode == "PARTIAL_PASS" || currentStatus.StatusCode == "CONDITIONAL"))
            return Result<QualityCheckDto>.Failure($"Quality Check {qc.CheckNo} is already completed ({currentStatus.StatusName}).");

        var items = await _context.QualityCheckItem
            .Where(i => i.QualityCheckId == qc.Id && !i.IsDelete)
            .OrderBy(i => i.LineNo)
            .ToListAsync(cancellationToken);

        var grItemIds = items.Where(i => i.GoodsReceiptItemId.HasValue).Select(i => i.GoodsReceiptItemId!.Value).ToList();
        var grItems = await _context.GoodsReceiptItem.AsNoTracking()
            .Where(g => grItemIds.Contains(g.Id) && !g.IsDelete)
            .ToDictionaryAsync(g => g.Id, g => g, cancellationToken);

        var actor = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        var now = DateTime.UtcNow;

        var previousRemark = qc.Remarks;
        qc.InspectorUserId = dto.InspectorUserId ?? actor;
        qc.InspectedDate = dto.InspectedDate ?? now;
        qc.IsConditionalApproval = dto.IsConditionalApproval;
        qc.CertificateNo = dto.CertificateNo?.Trim();
        qc.AttachmentData = dto.AttachmentData;
        qc.Remarks = dto.Remarks?.Trim();
        qc.UpdatedBy = actor;
        qc.UpdatedOn = now;

        foreach (var lineDto in dto.Items)
        {
            var qcItem = items.FirstOrDefault(i => i.Id == lineDto.QualityCheckItemId);
            if (qcItem == null)
                return Result<QualityCheckDto>.Failure($"Quality check line {lineDto.QualityCheckItemId} not found.");

            if (!qcItem.IsReleasedToStock)
            {
                if (qcItem.GoodsReceiptItemId.HasValue && grItems.TryGetValue(qcItem.GoodsReceiptItemId.Value, out var grItem))
                {
                    var total = lineDto.AcceptedQuantity + lineDto.RejectedQuantity;
                    if (Math.Abs(total - grItem.ReceivedQuantity) > 0.001m)
                    {
                        return Result<QualityCheckDto>.Failure(
                            $"Line {qcItem.LineNo}: Accepted ({lineDto.AcceptedQuantity}) + Rejected ({lineDto.RejectedQuantity}) = {total} must equal Received Quantity ({grItem.ReceivedQuantity}).");
                    }
                }

                if (lineDto.RejectedQuantity > 0m && !lineDto.ReasonCodeId.HasValue)
                    return Result<QualityCheckDto>.Failure($"Line {qcItem.LineNo}: A Defect Reason Code is required when Rejected Quantity > 0.");

                var disposition = (lineDto.Disposition ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(disposition) || disposition == "PENDING" || disposition == "PARTIAL_PASS" || disposition == "REJECTED" || disposition == "PASSED")
                {
                    disposition = lineDto.AcceptedQuantity > 0m && lineDto.RejectedQuantity > 0m
                        ? "PARTIAL_ACCEPT_AND_RETURN"
                        : (lineDto.RejectedQuantity > 0m ? "RETURN_TO_VENDOR" : "ACCEPT_TO_STOCK");
                }

                qcItem.SampledQuantity = lineDto.SampledQuantity > 0m ? lineDto.SampledQuantity : (lineDto.AcceptedQuantity + lineDto.RejectedQuantity);
                qcItem.AcceptedQuantity = lineDto.AcceptedQuantity;
                qcItem.RejectedQuantity = lineDto.RejectedQuantity;
                qcItem.AcceptedWeightKg = lineDto.AcceptedWeightKg;
                qcItem.RejectedWeightKg = lineDto.RejectedWeightKg;
                qcItem.ReasonCodeId = lineDto.ReasonCodeId;
                qcItem.Disposition = disposition;
                qcItem.Remarks = lineDto.Remarks?.Trim();
                qcItem.StatusId = lineDto.AcceptedQuantity > 0m && lineDto.RejectedQuantity > 0m
                    ? partialStatus.Id
                    : (lineDto.RejectedQuantity > 0m ? rejectedStatus.Id : (dto.IsConditionalApproval ? conditionalStatus.Id : passedStatus.Id));
                qcItem.UpdatedBy = actor;
                qcItem.UpdatedOn = now;
            }

            if (lineDto.Parameters != null)
            {
                var existingParams = await _context.QualityCheckParameter
                    .Where(p => p.QualityCheckItemId == qcItem.Id && !p.IsDelete)
                    .ToListAsync(cancellationToken);

                foreach (var pDto in lineDto.Parameters)
                {
                    var match = pDto.Id.HasValue && pDto.Id.Value > 0
                        ? existingParams.FirstOrDefault(p => p.Id == pDto.Id.Value)
                        : existingParams.FirstOrDefault(p => string.Equals(p.ParameterName, pDto.ParameterName.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (match != null)
                    {
                        match.ParameterName = pDto.ParameterName.Trim();
                        match.ExpectedSpec = pDto.ExpectedSpec?.Trim();
                        match.MeasuredValue = pDto.MeasuredValue?.Trim();
                        match.IsPassed = pDto.IsPassed;
                        match.Remarks = pDto.Remarks?.Trim();
                        match.UpdatedBy = actor;
                        match.UpdatedOn = now;
                    }
                    else
                    {
                        _context.QualityCheckParameter.Add(new QualityCheckParameter
                        {
                            QualityCheckItemId = qcItem.Id,
                            ParameterName = pDto.ParameterName.Trim(),
                            ExpectedSpec = pDto.ExpectedSpec?.Trim(),
                            MeasuredValue = pDto.MeasuredValue?.Trim(),
                            IsPassed = pDto.IsPassed,
                            Remarks = pDto.Remarks?.Trim(),
                            IsActive = true,
                            CreatedBy = actor,
                            CreatedOn = now,
                            UpdatedBy = actor,
                            UpdatedOn = now
                        });
                    }
                }
            }
        }

        // Derive final header status
        var anyAccepted = items.Any(i => i.AcceptedQuantity > 0m);
        var anyRejected = items.Any(i => i.RejectedQuantity > 0m);
        if (anyAccepted && !anyRejected)
            qc.StatusId = dto.IsConditionalApproval ? conditionalStatus.Id : passedStatus.Id;
        else if (anyAccepted && anyRejected)
            qc.StatusId = partialStatus.Id;
        else
            qc.StatusId = rejectedStatus.Id;

        await _context.SaveChangesAsync(cancellationToken);

        var qcRemarkType = anyAccepted && !anyRejected
            ? (dto.IsConditionalApproval ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Hold : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Approval)
            : anyRejected && !anyAccepted
                ? Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Rejection
                : Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.Correction;

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.InwardQualityCheck,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.QualityCheck,
            qc.Id, qc.CheckNo, previousRemark, qc.Remarks,
            qc.BranchId, qc.PlantId, actor, qcRemarkType, cancellationToken);

        var autoCreateCfg = await _context.Configuration.AsNoTracking()
            .FirstOrDefaultAsync(c => c.BranchId == qc.BranchId && c.Configkey == "AUTO_CREATE_RETURN_ON_QA_REJECT" && !c.IsDelete, cancellationToken);
        var autoCreateReturn = dto.AutoCreateReturnForRejected &&
                               (autoCreateCfg == null || !string.Equals(autoCreateCfg.ConfigValue, "false", StringComparison.OrdinalIgnoreCase));

        Domain.Entities.Core.InwardReturn? createdReturn = null;

        foreach (var qcItem in items)
        {
            if (dto.AutoReleaseAcceptedToStock && qcItem.AcceptedQuantity > 0m && !qcItem.IsReleasedToStock)
            {
                var relRes = await QualityReleaseHelper.ReleaseLineToInventoryAsync(_context, qc, qcItem, actor, cancellationToken);
                if (!relRes.IsSuccess)
                    return Result<QualityCheckDto>.Failure(relRes.Message);
            }

            if (autoCreateReturn && qcItem.RejectedQuantity > 0m &&
                (qcItem.Disposition == "RETURN_TO_VENDOR" || 
                 qcItem.Disposition == "PARTIAL_ACCEPT_AND_RETURN" || 
                 qcItem.Disposition == "PARTIAL_PASS" || 
                 qcItem.Disposition == "REJECT" || 
                 qcItem.Disposition == "REJECTED"))
            {
                createdReturn = await QualityReleaseHelper.EnsureInwardReturnForRejectedLineAsync(_context, qc, qcItem, actor, cancellationToken);
            }
        }

        await QualityReleaseHelper.SyncGoodsReceiptStatusFromQualityAsync(_context, qc, actor, cancellationToken);

        var refreshed = await new Queries.GetQualityCheckByIdQueryHandler(_context)
            .Handle(new Queries.GetQualityCheckByIdQuery(qc.Id, qc.BranchId), cancellationToken);

        return Result<QualityCheckDto>.Success(refreshed!, $"Quality Check {qc.CheckNo} finalized successfully.");
    }
}
