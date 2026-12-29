using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Queries;

public record GetAllSurfaceTreatmentOrderRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<SurfaceTreatmentOrderRecordDto>>;

public sealed class GetAllSurfaceTreatmentOrderRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllSurfaceTreatmentOrderRecordsQuery, List<SurfaceTreatmentOrderRecordDto>>
{
    public async Task<List<SurfaceTreatmentOrderRecordDto>> Handle(GetAllSurfaceTreatmentOrderRecordsQuery request, CancellationToken ct)
    {
        var query = context.SurfaceTreatmentOrder.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new SurfaceTreatmentOrderRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                OrderNo = e.OrderNo,
                SalesOrderId = e.SalesOrderId,
                FinishMasterId = e.FinishMasterId,
                TreatmentMasterId = e.TreatmentMasterId,
                VendorSupplierId = e.VendorSupplierId,
                StatusId = e.StatusId,
                ProductionOperationId = e.ProductionOperationId,
                RequiredDate = e.RequiredDate,
                OperatorUserId = e.OperatorUserId,
                IsOutsourced = e.IsOutsourced,
                RequestKey = e.RequestKey,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}