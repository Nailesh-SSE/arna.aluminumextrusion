using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingRawMaterial.Queries;

public record GetAllMeltingRawMaterialRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<MeltingRawMaterialRecordDto>>;

public sealed class GetAllMeltingRawMaterialRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllMeltingRawMaterialRecordsQuery, List<MeltingRawMaterialRecordDto>>
{
    public async Task<List<MeltingRawMaterialRecordDto>> Handle(GetAllMeltingRawMaterialRecordsQuery request, CancellationToken ct)
    {
        var query = context.MeltingRawMaterial.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new MeltingRawMaterialRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                MeltingBatchId = e.MeltingBatchId,
                ItemId = e.ItemId,
                RawMaterialLotId = e.RawMaterialLotId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                ScrapRecoveryId = e.ScrapRecoveryId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}