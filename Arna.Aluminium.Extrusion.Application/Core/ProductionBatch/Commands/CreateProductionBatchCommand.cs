using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Commands;

public record CreateProductionBatchCommand(CreateProductionBatchDto Dto) : IRequest<Result<int>>;

public class CreateProductionBatchCommandHandler : IRequestHandler<CreateProductionBatchCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;
    public CreateProductionBatchCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProductionBatchCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto.BranchId <= 0 || dto.PlantId <= 0 || dto.ProductionOrderItemId <= 0 || string.IsNullOrWhiteSpace(dto.BatchNo) || dto.UomId <= 0 || dto.StatusId <= 0 || dto.ItemId <= 0)
            return Result<int>.Failure("Branch, Plant, Production Order Item, Batch No, Item, UOM, and Status are required.");

        string batchNo = dto.BatchNo.Trim().ToUpper();
        bool exists = await _context.ProductionBatch.AnyAsync(b => b.BranchId == dto.BranchId && b.PlantId == dto.PlantId && b.BatchNo.ToUpper() == batchNo && !b.IsDelete, cancellationToken);
        if (exists) return Result<int>.Failure($"Production Batch '{batchNo}' already exists for this plant.");

        var operationIds = await _context.ProductionOperation.AsNoTracking()
            .Where(op => op.ProductionOrderItemId == dto.ProductionOrderItemId && !op.IsDelete)
            .Select(op => op.Id)
            .ToListAsync(cancellationToken);
        bool stretchingCompleted = await _context.StretchingLog.AsNoTracking()
            .AnyAsync(s => operationIds.Contains(s.ProductionOperationId) && !s.IsDelete && s.EndTime != null, cancellationToken);
        if (!stretchingCompleted)
            return Result<int>.Failure("Production Batch cannot be created until stretching is completed (a Stretching Log with End Time is required for this Production Order Item).");

        int userId = dto.CreatedBy > 0 ? dto.CreatedBy : 1;
        var entity = new Domain.Entities.Core.ProductionBatch
        {
            BranchId = dto.BranchId,
            PlantId = dto.PlantId,
            ProductionOrderItemId = dto.ProductionOrderItemId,
            BatchNo = batchNo,
            ProfileId = dto.ProfileId > 0 ? dto.ProfileId : null,
            AlloyId = dto.AlloyId > 0 ? dto.AlloyId : null,
            TargetTemperId = dto.TargetTemperId > 0 ? dto.TargetTemperId : null,
            Quantity = dto.Quantity >= 0 ? dto.Quantity : 0,
            UomId = dto.UomId,
            Weight = dto.Weight >= 0 ? dto.Weight : 0,
            StatusId = dto.StatusId,
            ItemId = dto.ItemId,
            RequiredLengthMm = dto.RequiredLengthMm > 0 ? dto.RequiredLengthMm : null,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = userId,
            UpdatedOn = DateTime.UtcNow
        };

        _context.ProductionBatch.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(entity.Id, "Production batch created successfully.");
    }
}
