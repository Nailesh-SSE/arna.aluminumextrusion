using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Commands;

public record UpdateProductionBatchCommand(UpdateProductionBatchDto Dto) : IRequest<Result>;

public class UpdateProductionBatchCommandHandler : IRequestHandler<UpdateProductionBatchCommand, Result>
{
    private readonly IApplicationDbContext _context;
    public UpdateProductionBatchCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateProductionBatchCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.ProductionBatch.FirstOrDefaultAsync(e => e.Id == dto.Id && !e.IsDelete, cancellationToken);
        if (entity == null) return Result.Failure("Production batch not found.");

        var currentStatus = await _context.StatusMaster.AsNoTracking()
            .Where(s => s.Id == entity.StatusId)
            .Select(s => s.StatusCode)
            .FirstOrDefaultAsync(cancellationToken);
        if (currentStatus == "RELEASED" || currentStatus == "COMPLETED" || currentStatus == "SCRAPPED")
            return Result.Failure($"Cannot edit Production Batch '{entity.BatchNo}' because its status is {currentStatus}.");

        string batchNo = dto.BatchNo.Trim().ToUpper();
        bool exists = await _context.ProductionBatch.AnyAsync(b => b.BranchId == dto.BranchId && b.PlantId == dto.PlantId && b.BatchNo.ToUpper() == batchNo && b.Id != dto.Id && !b.IsDelete, cancellationToken);
        if (exists) return Result.Failure($"Production Batch '{batchNo}' already exists for this plant.");

        int userId = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        entity.BranchId = dto.BranchId;
        entity.PlantId = dto.PlantId;
        entity.ProductionOrderItemId = dto.ProductionOrderItemId;
        entity.BatchNo = batchNo;
        entity.ProfileId = dto.ProfileId > 0 ? dto.ProfileId : null;
        entity.AlloyId = dto.AlloyId > 0 ? dto.AlloyId : null;
        entity.TargetTemperId = dto.TargetTemperId > 0 ? dto.TargetTemperId : null;
        entity.Quantity = dto.Quantity >= 0 ? dto.Quantity : 0;
        entity.UomId = dto.UomId;
        entity.Weight = dto.Weight >= 0 ? dto.Weight : 0;
        entity.StatusId = dto.StatusId;
        entity.ItemId = dto.ItemId;
        entity.RequiredLengthMm = dto.RequiredLengthMm > 0 ? dto.RequiredLengthMm : null;
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = userId;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Production batch updated successfully.");
    }
}
