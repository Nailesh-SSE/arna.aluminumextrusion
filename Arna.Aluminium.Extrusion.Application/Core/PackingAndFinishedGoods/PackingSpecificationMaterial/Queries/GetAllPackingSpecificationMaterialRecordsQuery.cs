using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Queries;

public record GetAllPackingSpecificationMaterialRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingSpecificationMaterialRecordDto>>;

public sealed class GetAllPackingSpecificationMaterialRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingSpecificationMaterialRecordsQuery, List<PackingSpecificationMaterialRecordDto>>
{
    public async Task<List<PackingSpecificationMaterialRecordDto>> Handle(GetAllPackingSpecificationMaterialRecordsQuery request, CancellationToken ct)
    {
        var query = context.PackingSpecificationMaterial.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new PackingSpecificationMaterialRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                PackingSpecificationId = e.PackingSpecificationId,
                PackingMaterialId = e.PackingMaterialId,
                SequenceNo = e.SequenceNo,
                QuantityPerBundle = e.QuantityPerBundle,
                UomId = e.UomId,
                IsMandatory = e.IsMandatory,
                MaterialInstruction = e.MaterialInstruction,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}