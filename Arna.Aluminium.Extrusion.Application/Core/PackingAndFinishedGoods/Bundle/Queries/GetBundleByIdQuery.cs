using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Bundle.Queries;

public record GetBundleByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<BundleRecordDto>>;

public sealed class GetBundleByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBundleByIdQuery, Result<BundleRecordDto>>
{
    public async Task<Result<BundleRecordDto>> Handle(GetBundleByIdQuery request, CancellationToken ct)
    {
        var query = context.Bundle.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new BundleRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BundleNo = e.BundleNo,
                PackingOrderId = e.PackingOrderId,
                SalesOrderItemId = e.SalesOrderItemId,
                ProductionBatchId = e.ProductionBatchId,
                ItemId = e.ItemId,
                PackingSpecificationId = e.PackingSpecificationId,
                ProfileId = e.ProfileId,
                CustomerId = e.CustomerId,
                PackingTypeId = e.PackingTypeId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                NetWeight = e.NetWeight,
                GrossWeight = e.GrossWeight,
                StatusId = e.StatusId,
                BarcodeId = e.BarcodeId,
                PackedByUserId = e.PackedByUserId,
                PackedOn = e.PackedOn,
                PackingOrderItemId = e.PackingOrderItemId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<BundleRecordDto>.Success(dto)
            : Result<BundleRecordDto>.Failure("Bundle record not found.");
    }
}