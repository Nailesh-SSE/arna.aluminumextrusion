using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Commands;

public record SaveQualityCheckDraftCommand(SaveQualityCheckDraftDto Dto) : IRequest<Result>;

public class SaveQualityCheckDraftCommandValidator : AbstractValidator<SaveQualityCheckDraftCommand>
{
    public SaveQualityCheckDraftCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.BranchId).GreaterThan(0);
        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.QualityCheckItemId).GreaterThan(0);
            item.RuleFor(i => i.SampledQuantity).GreaterThanOrEqualTo(0);
            item.RuleFor(i => i.AcceptedQuantity).GreaterThanOrEqualTo(0);
            item.RuleFor(i => i.RejectedQuantity).GreaterThanOrEqualTo(0);
        });
    }
}

public class SaveQualityCheckDraftCommandHandler : IRequestHandler<SaveQualityCheckDraftCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public SaveQualityCheckDraftCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(SaveQualityCheckDraftCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var qc = await _context.QualityCheck
            .FirstOrDefaultAsync(q => q.Id == dto.Id && q.BranchId == dto.BranchId && !q.IsDelete, cancellationToken);
        if (qc == null)
            return Result.Failure("Quality Check record not found.");

        if (dto.PlantId > 0 && qc.PlantId != dto.PlantId)
            return Result.Failure("Quality Check does not belong to the selected plant.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == qc.StatusId && !s.IsDelete, cancellationToken);
        if (currentStatus != null && (currentStatus.StatusCode == "PASSED" || currentStatus.StatusCode == "REJECTED" || currentStatus.StatusCode == "PARTIAL_PASS"))
            return Result.Failure($"Quality Check {qc.CheckNo} is already finalized ({currentStatus.StatusName}) and cannot be modified as a draft.");

        var inProgressStatus = await _context.StatusMaster.AsNoTracking()
            .FirstOrDefaultAsync(s => s.BranchId == qc.BranchId && s.StatusGroup == "QUALITY" && s.StatusCode == "IN_PROGRESS" && !s.IsDelete, cancellationToken);

        var items = await _context.QualityCheckItem
            .Where(i => i.QualityCheckId == qc.Id && !i.IsDelete)
            .ToListAsync(cancellationToken);

        var grItemIds = items.Where(i => i.GoodsReceiptItemId.HasValue).Select(i => i.GoodsReceiptItemId!.Value).ToList();
        var grQuantities = await _context.GoodsReceiptItem.AsNoTracking()
            .Where(g => grItemIds.Contains(g.Id) && !g.IsDelete)
            .ToDictionaryAsync(g => g.Id, g => g.ReceivedQuantity, cancellationToken);

        var now = DateTime.UtcNow;
        var actor = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;

        var previousRemark = qc.Remarks;
        qc.InspectorUserId = dto.InspectorUserId ?? actor;
        qc.InspectedDate = dto.InspectedDate ?? qc.InspectedDate ?? now;
        qc.IsConditionalApproval = dto.IsConditionalApproval;
        qc.CertificateNo = dto.CertificateNo?.Trim();
        qc.AttachmentData = dto.AttachmentData;
        qc.Remarks = dto.Remarks?.Trim();
        if (inProgressStatus != null)
            qc.StatusId = inProgressStatus.Id;
        qc.UpdatedBy = actor;
        qc.UpdatedOn = now;

        foreach (var lineDto in dto.Items)
        {
            var qcItem = items.FirstOrDefault(i => i.Id == lineDto.QualityCheckItemId);
            if (qcItem == null)
                return Result.Failure($"Quality check line {lineDto.QualityCheckItemId} not found.");

            if (qcItem.IsReleasedToStock)
                continue;

            if (qcItem.GoodsReceiptItemId.HasValue && grQuantities.TryGetValue(qcItem.GoodsReceiptItemId.Value, out var receivedQty))
            {
                if (lineDto.AcceptedQuantity + lineDto.RejectedQuantity > receivedQty + 0.0001m)
                    return Result.Failure($"Line {qcItem.LineNo}: Accepted ({lineDto.AcceptedQuantity}) + Rejected ({lineDto.RejectedQuantity}) cannot exceed Received ({receivedQty}).");
            }

            qcItem.SampledQuantity = lineDto.SampledQuantity;
            qcItem.AcceptedQuantity = lineDto.AcceptedQuantity;
            qcItem.RejectedQuantity = lineDto.RejectedQuantity;
            qcItem.AcceptedWeightKg = lineDto.AcceptedWeightKg;
            qcItem.RejectedWeightKg = lineDto.RejectedWeightKg;
            qcItem.ReasonCodeId = lineDto.ReasonCodeId;
            qcItem.Disposition = string.IsNullOrWhiteSpace(lineDto.Disposition) ? qcItem.Disposition : lineDto.Disposition.Trim();
            qcItem.Remarks = lineDto.Remarks?.Trim();
            if (inProgressStatus != null)
                qcItem.StatusId = inProgressStatus.Id;
            qcItem.UpdatedBy = actor;
            qcItem.UpdatedOn = now;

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

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.InwardQualityCheck,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.QualityCheck,
            qc.Id, qc.CheckNo, previousRemark, qc.Remarks,
            qc.BranchId, qc.PlantId, actor,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result.Success($"Quality Check {qc.CheckNo} draft saved.");
    }
}
