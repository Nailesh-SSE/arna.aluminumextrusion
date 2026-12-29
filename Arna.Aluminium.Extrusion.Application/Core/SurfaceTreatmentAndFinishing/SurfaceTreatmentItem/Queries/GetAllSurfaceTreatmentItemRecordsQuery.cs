using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Queries;

public record GetAllSurfaceTreatmentItemRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<SurfaceTreatmentItemRecordDto>>;

public sealed class GetAllSurfaceTreatmentItemRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllSurfaceTreatmentItemRecordsQuery, List<SurfaceTreatmentItemRecordDto>>
{
    public async Task<List<SurfaceTreatmentItemRecordDto>> Handle(GetAllSurfaceTreatmentItemRecordsQuery request, CancellationToken ct)
    {
        var query = context.SurfaceTreatmentItem.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new SurfaceTreatmentItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                SurfaceTreatmentOrderId = e.SurfaceTreatmentOrderId,
                ProductionBatchId = e.ProductionBatchId,
                InputQuantity = e.InputQuantity,
                InputWeight = e.InputWeight,
                RequiredColourCode = e.RequiredColourCode,
                OutputQuantity = e.OutputQuantity,
                OutputWeight = e.OutputWeight,
                SourceWIPBatchId = e.SourceWIPBatchId,
                UomId = e.UomId,
                OutputWIPBatchId = e.OutputWIPBatchId,
                ProductionRejectionId = e.ProductionRejectionId,
                CoatingWeight = e.CoatingWeight,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}