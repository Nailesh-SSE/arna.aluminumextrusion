using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;

public record CreateCastingBatchCommand(CreateCastingBatchDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateCastingBatchCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateCastingBatchCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCastingBatchCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (dto.HeatAllocations.Count == 0) return Result<int>.Failure("At least one melting heat allocation is required for casting.");

        return await context.ExecuteInTransactionAsync(async token =>
        {
            var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, token);
            if (!scope.Ok) return Result<int>.Failure(scope.Error);

            var billetSpec = await context.BilletCastMaster.AsNoTracking().FirstOrDefaultAsync(b => b.Id == dto.BilletCastMasterId && b.BranchId == request.BranchId && !b.IsDelete, token);
            if (billetSpec == null) return Result<int>.Failure("BilletCastMaster specification not found.");

            var pouredStatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.CastingBatch, StatusConstants.Codes.Poured, token);

            decimal totalWeight = 0m, totalQty = 0m;
            var cast = new Domain.Entities.Core.CastingBatch
            {
                CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                BatchNo = DownstreamScopeHelper.GenerateDocNo("CST", request.PlantId), MachineId = dto.MachineId, AlloyId = dto.AlloyId,
                Diameter = billetSpec.DiameterMm, BilletCastMasterId = billetSpec.Id, WarehouseLocationId = dto.WarehouseLocationId,
                OutputUomId = dto.OutputUomId, StartTime = DateTime.UtcNow, OperatorUserId = request.UserId, StatusId = pouredStatusId,
                IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
            };
            context.CastingBatch.Add(cast);
            await context.SaveChangesAsync(token);

            foreach (var alloc in dto.HeatAllocations)
            {
                if (alloc.Weight <= 0) return Result<int>.Failure("Allocated heat weight must be greater than zero.");
                var heat = await context.MeltingBatch.FirstOrDefaultAsync(m => m.Id == alloc.MeltingBatchId && m.BranchId == request.BranchId && m.PlantId == request.PlantId && !m.IsDelete, token);
                if (heat == null) return Result<int>.Failure($"MeltingBatch #{alloc.MeltingBatchId} not found in your scope.");
                var used = await context.MeltingOutput.AsNoTracking().Where(o => o.MeltingBatchId == heat.Id && !o.IsDelete).SumAsync(o => (decimal?)o.Weight, token) ?? 0m;
                if (used + alloc.Weight > heat.TotalInputWeight) return Result<int>.Failure($"Allocation exceeds remaining melt weight for Heat {heat.HeatNo}.");
                heat.TotalOutputWeight += alloc.Weight;
                heat.UpdatedBy = request.UserId;
                heat.UpdatedOn = DateTime.UtcNow;

                context.MeltingOutput.Add(new Domain.Entities.Core.MeltingOutput
                {
                    CompanyId = scope.CompanyId, BranchId = request.BranchId, PlantId = request.PlantId,
                    MeltingBatchId = heat.Id, CastingBatchId = cast.Id, OutputType = "CASTING",
                    Quantity = alloc.Quantity > 0 ? alloc.Quantity : 1m, UomId = alloc.UomId > 0 ? alloc.UomId : dto.OutputUomId,
                    Weight = alloc.Weight, OutputDateTime = DateTime.UtcNow,
                    IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
                });
                totalWeight += alloc.Weight;
                totalQty += alloc.Quantity;
            }
            cast.Weight = totalWeight;
            cast.OutputQuantity = totalQty;
            await context.SaveChangesAsync(token);
            return Result<int>.Success(cast.Id, $"Casting batch {cast.BatchNo} created from {dto.HeatAllocations.Count} heat(s) ({totalWeight} kg).");
        }, ct);
    }
}
