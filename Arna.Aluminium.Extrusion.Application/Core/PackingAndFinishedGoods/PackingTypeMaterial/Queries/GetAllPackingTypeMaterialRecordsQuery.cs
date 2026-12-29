using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingTypeMaterial.Queries;

public record GetAllPackingTypeMaterialRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingTypeMaterialRecordDto>>;

public sealed class GetAllPackingTypeMaterialRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingTypeMaterialRecordsQuery, List<PackingTypeMaterialRecordDto>>
{
    public async Task<List<PackingTypeMaterialRecordDto>> Handle(GetAllPackingTypeMaterialRecordsQuery request, CancellationToken ct)
    {
        var query = context.PackingTypeMaterial.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new PackingTypeMaterialRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                PackingTypeId = e.PackingTypeId,
                PackingMaterialId = e.PackingMaterialId,
                SequenceNo = e.SequenceNo,
                StandardQuantity = e.StandardQuantity,
                UomId = e.UomId,
                IsMandatory = e.IsMandatory,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}