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

namespace Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;

public class CreateMaterialRequestCommand : IRequest<Result<int>>
{
    public CreateMaterialRequestDto Dto { get; set; } = new();

    public CreateMaterialRequestCommand() { }
    public CreateMaterialRequestCommand(CreateMaterialRequestDto dto) => Dto = dto;
}

public class CreateMaterialRequestCommandHandler : IRequestHandler<CreateMaterialRequestCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator? _docNoGenerator;

    public CreateMaterialRequestCommandHandler(IApplicationDbContext context, IDocumentNumberGenerator? docNoGenerator = null)
    {
        _context = context;
        _docNoGenerator = docNoGenerator;
    }

    public async Task<Result<int>> Handle(CreateMaterialRequestCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var plant = await _context.Plant.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Dto.PlantId && !p.IsDelete, cancellationToken);
        if (plant == null)
            return Result<int>.Failure("Selected plant does not exist.");

        if (string.IsNullOrWhiteSpace(request.Dto.RequestNo))
        {
            if (_docNoGenerator != null)
            {
                request.Dto.RequestNo = await _docNoGenerator.NextAsync(request.Dto.BranchId, request.Dto.PlantId, "MRQ", DateTime.UtcNow.ToString("yyyyMM"), 4, cancellationToken);
            }
            else
            {
                var count = await _context.MaterialRequest.CountAsync(m => m.BranchId == request.Dto.BranchId && m.PlantId == request.Dto.PlantId, cancellationToken);
                request.Dto.RequestNo = $"MRQ-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";
            }
        }

        var exists = await _context.MaterialRequest
            .AnyAsync(m => m.BranchId == request.Dto.BranchId &&
                           m.PlantId == request.Dto.PlantId &&
                           m.RequestNo.ToLower() == request.Dto.RequestNo.Trim().ToLower() &&
                           !m.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure($"Material Request '{request.Dto.RequestNo.Trim().ToUpper()}' is already present.");

        if (request.Dto.ProductionOrderId is > 0)
        {
            var existingForPo = await _context.MaterialRequest.AsNoTracking()
                .Where(m => m.ProductionOrderId == request.Dto.ProductionOrderId && !m.IsDelete)
                .Select(m => m.RequestNo)
                .FirstOrDefaultAsync(cancellationToken);
            if (!string.IsNullOrWhiteSpace(existingForPo))
                return Result<int>.Failure($"A material request (#{existingForPo}) is already present for this Production Order.");
        }

        if (request.Dto.Items == null || !request.Dto.Items.Any())
            return Result<int>.Failure("Material request must contain at least one item line.");

        var entity = new Domain.Entities.Core.MaterialRequest
        {
            BranchId = request.Dto.BranchId,
            PlantId = request.Dto.PlantId,
            RequestNo = request.Dto.RequestNo.Trim().ToUpper(),
            ProductionOrderId = request.Dto.ProductionOrderId > 0 ? request.Dto.ProductionOrderId : null,
            RequestedByUserId = request.Dto.RequestedByUserId > 0 ? request.Dto.RequestedByUserId : 1,
            RequestDate = request.Dto.RequestDate,
            StatusId = request.Dto.StatusId,
            Remarks = request.Dto.Remarks?.Trim(),
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.MaterialRequest.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        int lineNo = 1;
        foreach (var itemDto in request.Dto.Items)
        {
            var item = new MaterialRequestItem
            {
                MaterialRequestId = entity.Id,
                LineNo = lineNo++,
                ProductionOrderItemId = itemDto.ProductionOrderItemId > 0 ? itemDto.ProductionOrderItemId : null,
                BillOfMaterialItemId = itemDto.BillOfMaterialItemId > 0 ? itemDto.BillOfMaterialItemId : null,
                ItemId = itemDto.ItemId,
                AlloyId = itemDto.AlloyId > 0 ? itemDto.AlloyId : null,
                RequestedQuantity = itemDto.RequestedQuantity,
                UomId = itemDto.UomId,
                RequestedWeight = itemDto.RequestedWeight,
                RequiredByProcessId = itemDto.RequiredByProcessId > 0 ? itemDto.RequiredByProcessId : null,
                RequiredByDate = itemDto.RequiredByDate,
                Priority = itemDto.Priority > 0 ? itemDto.Priority : 1,
                Remarks = itemDto.Remarks?.Trim(),
                IsActive = true,
                IsDelete = false,
                CreatedBy = entity.CreatedBy,
                CreatedOn = DateTime.Now,
                UpdatedBy = entity.CreatedBy,
                UpdatedOn = DateTime.Now
            };
            _context.MaterialRequestItem.Add(item);
        }

        await _context.SaveChangesAsync(cancellationToken);

        await Arna.Aluminium.Extrusion.Application.Common.Remarks.EntityRemarkLogger.LogIfChangedCoreAsync(
            _context,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Modules.MaterialRequest,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Entities.MaterialRequest,
            entity.Id, entity.RequestNo, null, entity.Remarks,
            entity.BranchId, entity.PlantId, entity.CreatedBy,
            Arna.Aluminium.Extrusion.Share.Constants.RemarkRegistry.Types.General, cancellationToken);

        return Result<int>.Success(entity.Id, "Material request created successfully.");
    }
}

