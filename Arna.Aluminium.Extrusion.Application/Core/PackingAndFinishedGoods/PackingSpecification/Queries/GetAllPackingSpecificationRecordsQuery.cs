using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Queries;

public record GetAllPackingSpecificationRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingSpecificationRecordDto>>;

public sealed class GetAllPackingSpecificationRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingSpecificationRecordsQuery, List<PackingSpecificationRecordDto>>
{
    public async Task<List<PackingSpecificationRecordDto>> Handle(GetAllPackingSpecificationRecordsQuery request, CancellationToken ct)
    {
        var query = context.PackingSpecification.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new PackingSpecificationRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                PackingSpecificationCode = e.PackingSpecificationCode,
                PackingSpecificationName = e.PackingSpecificationName,
                CustomerId = e.CustomerId,
                ItemId = e.ItemId,
                ProfileId = e.ProfileId,
                PackingTypeId = e.PackingTypeId,
                PackingBasis = e.PackingBasis,
                BundleQuantity = e.BundleQuantity,
                BundleQuantityUomId = e.BundleQuantityUomId,
                LabelRequired = e.LabelRequired,
                LabelInstruction = e.LabelInstruction,
                SpecialInstruction = e.SpecialInstruction,
                EffectiveFrom = e.EffectiveFrom,
                EffectiveTo = e.EffectiveTo,
                IsDefault = e.IsDefault,
                StatusId = e.StatusId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}