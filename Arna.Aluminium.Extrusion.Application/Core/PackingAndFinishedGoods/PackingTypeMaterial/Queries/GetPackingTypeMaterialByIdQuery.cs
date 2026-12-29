using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingTypeMaterial.Queries;

public record GetPackingTypeMaterialByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<PackingTypeMaterialRecordDto>>;

public sealed class GetPackingTypeMaterialByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPackingTypeMaterialByIdQuery, Result<PackingTypeMaterialRecordDto>>
{
    public async Task<Result<PackingTypeMaterialRecordDto>> Handle(GetPackingTypeMaterialByIdQuery request, CancellationToken ct)
    {
        var query = context.PackingTypeMaterial.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<PackingTypeMaterialRecordDto>.Success(dto)
            : Result<PackingTypeMaterialRecordDto>.Failure("PackingTypeMaterial record not found.");
    }
}