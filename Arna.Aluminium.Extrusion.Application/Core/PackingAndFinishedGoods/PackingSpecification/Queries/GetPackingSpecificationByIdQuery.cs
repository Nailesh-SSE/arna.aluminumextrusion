using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Queries;

public record GetPackingSpecificationByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<PackingSpecificationRecordDto>>;

public sealed class GetPackingSpecificationByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPackingSpecificationByIdQuery, Result<PackingSpecificationRecordDto>>
{
    public async Task<Result<PackingSpecificationRecordDto>> Handle(GetPackingSpecificationByIdQuery request, CancellationToken ct)
    {
        var query = context.PackingSpecification.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<PackingSpecificationRecordDto>.Success(dto)
            : Result<PackingSpecificationRecordDto>.Failure("PackingSpecification record not found.");
    }
}