using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrder.Queries;

public record GetPackingOrderByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<PackingOrderRecordDto>>;

public sealed class GetPackingOrderByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPackingOrderByIdQuery, Result<PackingOrderRecordDto>>
{
    public async Task<Result<PackingOrderRecordDto>> Handle(GetPackingOrderByIdQuery request, CancellationToken ct)
    {
        var query = context.PackingOrder.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new PackingOrderRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                PackingOrderNo = e.PackingOrderNo,
                SalesOrderId = e.SalesOrderId,
                ProductionOrderId = e.ProductionOrderId,
                StatusId = e.StatusId,
                PlannedDate = e.PlannedDate,
                RequestKey = e.RequestKey,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<PackingOrderRecordDto>.Success(dto)
            : Result<PackingOrderRecordDto>.Failure("PackingOrder record not found.");
    }
}