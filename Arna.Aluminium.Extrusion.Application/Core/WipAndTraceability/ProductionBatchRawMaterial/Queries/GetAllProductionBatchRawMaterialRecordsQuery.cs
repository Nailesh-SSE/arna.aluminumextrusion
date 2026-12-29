using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Queries;

public record GetAllProductionBatchRawMaterialRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<ProductionBatchRawMaterialRecordDto>>;

public sealed class GetAllProductionBatchRawMaterialRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllProductionBatchRawMaterialRecordsQuery, List<ProductionBatchRawMaterialRecordDto>>
{
    public async Task<List<ProductionBatchRawMaterialRecordDto>> Handle(GetAllProductionBatchRawMaterialRecordsQuery request, CancellationToken ct)
    {
        var query = context.ProductionBatchRawMaterial.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}