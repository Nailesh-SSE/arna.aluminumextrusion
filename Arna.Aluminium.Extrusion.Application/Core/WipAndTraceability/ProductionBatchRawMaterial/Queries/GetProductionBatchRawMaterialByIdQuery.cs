using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Queries;

public record GetProductionBatchRawMaterialByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<ProductionBatchRawMaterialRecordDto>>;

public sealed class GetProductionBatchRawMaterialByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductionBatchRawMaterialByIdQuery, Result<ProductionBatchRawMaterialRecordDto>>
{
    public async Task<Result<ProductionBatchRawMaterialRecordDto>> Handle(GetProductionBatchRawMaterialByIdQuery request, CancellationToken ct)
    {
        var query = context.ProductionBatchRawMaterial.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new ProductionBatchRawMaterialRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ProductionBatchId = e.ProductionBatchId,
                RawMaterialLotId = e.RawMaterialLotId,
                BilletHeatingChargeItemId = e.BilletHeatingChargeItemId,
                MaterialIssueItemId = e.MaterialIssueItemId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                ExtrusionRunItemId = e.ExtrusionRunItemId,
                ConsumptionDateTime = e.ConsumptionDateTime,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<ProductionBatchRawMaterialRecordDto>.Success(dto)
            : Result<ProductionBatchRawMaterialRecordDto>.Failure("ProductionBatchRawMaterial record not found.");
    }
}