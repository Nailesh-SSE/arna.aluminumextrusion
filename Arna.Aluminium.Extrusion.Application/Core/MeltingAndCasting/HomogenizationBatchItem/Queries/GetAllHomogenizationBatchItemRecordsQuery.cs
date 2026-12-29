using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatchItem.Queries;

public record GetAllHomogenizationBatchItemRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<HomogenizationBatchItemRecordDto>>;

public sealed class GetAllHomogenizationBatchItemRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllHomogenizationBatchItemRecordsQuery, List<HomogenizationBatchItemRecordDto>>
{
    public async Task<List<HomogenizationBatchItemRecordDto>> Handle(GetAllHomogenizationBatchItemRecordsQuery request, CancellationToken ct)
    {
        var query = context.HomogenizationBatchItem.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new HomogenizationBatchItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                HomogenizationBatchId = e.HomogenizationBatchId,
                CastingBatchId = e.CastingBatchId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                WarehouseLocationId = e.WarehouseLocationId,
                OutputWeight = e.OutputWeight,
                LossWeight = e.LossWeight,
                OutputLotId = e.OutputLotId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}