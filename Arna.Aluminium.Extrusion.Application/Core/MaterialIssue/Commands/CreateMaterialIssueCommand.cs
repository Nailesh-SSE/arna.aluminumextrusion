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

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;

public class CreateMaterialIssueCommand : IRequest<Result<int>>
{
    public CreateMaterialIssueDto Dto { get; set; } = new();

    public CreateMaterialIssueCommand() { }
    public CreateMaterialIssueCommand(CreateMaterialIssueDto dto) => Dto = dto;
}

public class CreateMaterialIssueCommandHandler : IRequestHandler<CreateMaterialIssueCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateMaterialIssueCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateMaterialIssueCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null)
            return Result<int>.Failure("Selected plant does not exist.");

        if (string.IsNullOrWhiteSpace(request.Dto.IssueNo))
        {
            if (_docNoGenerator != null)
            {
                request.Dto.IssueNo = await _docNoGenerator.NextAsync(request.Dto.BranchId, request.Dto.PlantId, "MI", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
            }
            else
            {
                var count = await _context.MaterialIssue.CountAsync(m => m.BranchId == request.Dto.BranchId && m.PlantId == request.Dto.PlantId, cancellationToken);
                request.Dto.IssueNo = $"ISS-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";
            }
        }

        var exists = await _context.MaterialIssue
            .AnyAsync(m => m.BranchId == request.Dto.BranchId &&
                           m.PlantId == request.Dto.PlantId &&
                           m.IssueNo.ToLower() == request.Dto.IssueNo.Trim().ToLower() &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A material issue with this number already exists.");

        if (request.Dto.MaterialRequestId.HasValue && request.Dto.MaterialRequestId.Value > 0)
        {
            var matReq = await _context.MaterialRequest.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == request.Dto.MaterialRequestId.Value && !r.IsDelete, cancellationToken);
            if (matReq != null)
            {
                var reqStatus = await _context.StatusMaster.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == matReq.StatusId && !s.IsDelete, cancellationToken);
                if (reqStatus != null && reqStatus.StatusCode != "APPROVED" && reqStatus.StatusCode != "PARTIALLY_ISSUED")
                    return Result<int>.Failure($"Cannot raise Material Issue for Material Request '{matReq.RequestNo}' because it is in '{reqStatus.StatusName}' status. Only APPROVED or PARTIALLY_ISSUED requests can be fulfilled by warehouse issue.");

                var totalRequested = await _context.MaterialRequestItem.AsNoTracking()
                    .Where(ri => ri.MaterialRequestId == matReq.Id && !ri.IsDelete && ri.IsActive)
                    .SumAsync(ri => (decimal?)(ri.RequestedQuantity ?? ri.RequestedWeight ?? 0m), cancellationToken) ?? 0m;

                var existingIssued = await _context.MaterialIssue.AsNoTracking()
                    .Where(mi => mi.MaterialRequestId == matReq.Id && !mi.IsDelete)
                    .Join(_context.MaterialIssueItem.AsNoTracking().Where(ii => !ii.IsDelete),
                        mi => mi.Id,
                        ii => ii.MaterialIssueId,
                        (mi, ii) => ii.IssuedQuantity)
                    .SumAsync(cancellationToken);

                var newIssued = request.Dto.Items?.Sum(i => i.IssuedQuantity) ?? 0m;
                if (totalRequested > 0 && existingIssued + newIssued > totalRequested)
                {
                    return Result<int>.Failure($"Total issued quantity ({existingIssued + newIssued:N2}) exceeds requested quantity ({totalRequested:N2}) for Material Request '{matReq.RequestNo}'.");
                }
            }
        }

        if (request.Dto.Items == null || !request.Dto.Items.Any())
            return Result<int>.Failure("Material issue must contain at least one item line.");

        var issue = new Domain.Entities.Core.MaterialIssue
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            IssueNo = request.Dto.IssueNo.Trim().ToUpper(),
            MaterialRequestId = request.Dto.MaterialRequestId > 0 ? request.Dto.MaterialRequestId : null,
            ProductionOrderId = request.Dto.ProductionOrderId > 0 ? request.Dto.ProductionOrderId : null,
            IssuedByUserId = request.Dto.IssuedByUserId > 0 ? request.Dto.IssuedByUserId : 1,
            IssueDateTime = request.Dto.IssueDateTime,
            StatusId = request.Dto.StatusId,
            Remarks = request.Dto.Remarks?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.MaterialIssue.Add(issue);
        await _context.SaveChangesAsync(cancellationToken);

        int lineNo = 1;
        foreach (var itemDto in request.Dto.Items)
        {
            var line = new MaterialIssueItem
            {
                MaterialIssueId = issue.Id,
                LineNo = lineNo++,
                MaterialRequestItemId = itemDto.MaterialRequestItemId > 0 ? itemDto.MaterialRequestItemId : null,
                ItemId = itemDto.ItemId,
                RawMaterialLotId = itemDto.RawMaterialLotId > 0 ? itemDto.RawMaterialLotId : null,
                WarehouseId = itemDto.WarehouseId,
                WarehouseLocationId = itemDto.WarehouseLocationId > 0 ? itemDto.WarehouseLocationId : null,
                IssuedQuantity = itemDto.IssuedQuantity,
                IssuedWeightKg = itemDto.IssuedWeightKg,
                UomId = itemDto.UomId,
                Remarks = itemDto.Remarks?.Trim(),
                IsActive = true,
                IsDelete = false,
                CreatedBy = issue.CreatedBy,
                CreatedOn = DateTime.Now,
                UpdatedBy = issue.CreatedBy,
                UpdatedOn = DateTime.Now
            };
            _context.MaterialIssueItem.Add(line);
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.MaterialIssue,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.MaterialIssue,
            issue.Id, issue.IssueNo, null, issue.Remarks,
            issue.BranchId, issue.PlantId, issue.CreatedBy,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        // If created directly in ISSUED or COMPLETED status, fulfill the Material Request
        if (issue.MaterialRequestId.HasValue && issue.MaterialRequestId.Value > 0)
        {
            var issueStatus = await _context.StatusMaster.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == issue.StatusId && !s.IsDelete, cancellationToken);
            if (issueStatus != null && (issueStatus.StatusCode == "ISSUED" || issueStatus.StatusCode == "COMPLETED"))
            {
                var req = await _context.MaterialRequest
                    .FirstOrDefaultAsync(r => r.Id == issue.MaterialRequestId.Value && !r.IsDelete, cancellationToken);
                if (req != null)
                {
                    var compStatus = await _context.StatusMaster.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StatusGroup == "MATERIAL_REQUEST" && (s.StatusCode == "COMPLETED" || s.StatusCode == "ISSUED") && !s.IsDelete, cancellationToken);
                    if (compStatus != null)
                    {
                        req.StatusId = compStatus.Id;
                        req.UpdatedBy = issue.CreatedBy;
                        req.UpdatedOn = DateTime.Now;
                        await _context.SaveChangesAsync(cancellationToken);
                    }
                }
            }
        }

        return Result<int>.Success(issue.Id, "Material issue created successfully.");
    }
}

