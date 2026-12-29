using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Queries;

public record GetPackingOrderItemByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<PackingOrderItemRecordDto>>;

public sealed class GetPackingOrderItemByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPackingOrderItemByIdQuery, Result<PackingOrderItemRecordDto>>
{
    public async Task<Result<PackingOrderItemRecordDto>> Handle(GetPackingOrderItemByIdQuery request, CancellationToken ct)
    {
        var query = context.PackingOrderItem.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new PackingOrderItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                PackingOrderId = e.PackingOrderId,
                LineNo = e.LineNo,
                ProductionBatchId = e.ProductionBatchId,
                ItemId = e.ItemId,
                PackingTypeId = e.PackingTypeId,
                RequiredQuantity = e.RequiredQuantity,
                PackingSpecificationId = e.PackingSpecificationId,
                RequiredLengthMm = e.RequiredLengthMm,
                StatusId = e.StatusId,
                CustomerSpecification = e.CustomerSpecification,
                QualityReleaseId = e.QualityReleaseId,
                SourceWIPBatchId = e.SourceWIPBatchId,
                UomId = e.UomId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<PackingOrderItemRecordDto>.Success(dto)
            : Result<PackingOrderItemRecordDto>.Failure("PackingOrderItem record not found.");
    }
}