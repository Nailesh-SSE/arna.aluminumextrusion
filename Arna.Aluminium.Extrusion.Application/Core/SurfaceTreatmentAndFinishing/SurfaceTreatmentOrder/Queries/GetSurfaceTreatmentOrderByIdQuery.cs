using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Queries;

public record GetSurfaceTreatmentOrderByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<SurfaceTreatmentOrderRecordDto>>;

public sealed class GetSurfaceTreatmentOrderByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSurfaceTreatmentOrderByIdQuery, Result<SurfaceTreatmentOrderRecordDto>>
{
    public async Task<Result<SurfaceTreatmentOrderRecordDto>> Handle(GetSurfaceTreatmentOrderByIdQuery request, CancellationToken ct)
    {
        var query = context.SurfaceTreatmentOrder.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<SurfaceTreatmentOrderRecordDto>.Success(dto)
            : Result<SurfaceTreatmentOrderRecordDto>.Failure("SurfaceTreatmentOrder record not found.");
    }
}