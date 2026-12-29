using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Queries;

public record GetAllPackingOrderItemRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingOrderItemRecordDto>>;

public sealed class GetAllPackingOrderItemRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingOrderItemRecordsQuery, List<PackingOrderItemRecordDto>>
{
    public async Task<List<PackingOrderItemRecordDto>> Handle(GetAllPackingOrderItemRecordsQuery request, CancellationToken ct)
    {
        var query = context.PackingOrderItem.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}