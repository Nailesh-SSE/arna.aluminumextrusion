using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingRawMaterial.Queries;

public record GetMeltingRawMaterialByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<MeltingRawMaterialRecordDto>>;

public sealed class GetMeltingRawMaterialByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMeltingRawMaterialByIdQuery, Result<MeltingRawMaterialRecordDto>>
{
    public async Task<Result<MeltingRawMaterialRecordDto>> Handle(GetMeltingRawMaterialByIdQuery request, CancellationToken ct)
    {
        var query = context.MeltingRawMaterial.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<MeltingRawMaterialRecordDto>.Success(dto)
            : Result<MeltingRawMaterialRecordDto>.Failure("MeltingRawMaterial record not found.");
    }
}