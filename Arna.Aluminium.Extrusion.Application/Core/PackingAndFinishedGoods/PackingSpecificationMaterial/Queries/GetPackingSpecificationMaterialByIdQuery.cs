using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Queries;

public record GetPackingSpecificationMaterialByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<PackingSpecificationMaterialRecordDto>>;

public sealed class GetPackingSpecificationMaterialByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPackingSpecificationMaterialByIdQuery, Result<PackingSpecificationMaterialRecordDto>>
{
    public async Task<Result<PackingSpecificationMaterialRecordDto>> Handle(GetPackingSpecificationMaterialByIdQuery request, CancellationToken ct)
    {
        var query = context.PackingSpecificationMaterial.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<PackingSpecificationMaterialRecordDto>.Success(dto)
            : Result<PackingSpecificationMaterialRecordDto>.Failure("PackingSpecificationMaterial record not found.");
    }
}