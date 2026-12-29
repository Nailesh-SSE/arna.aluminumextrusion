using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Queries;

public record GetSurfaceTreatmentItemByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<SurfaceTreatmentItemRecordDto>>;

public sealed class GetSurfaceTreatmentItemByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSurfaceTreatmentItemByIdQuery, Result<SurfaceTreatmentItemRecordDto>>
{
    public async Task<Result<SurfaceTreatmentItemRecordDto>> Handle(GetSurfaceTreatmentItemByIdQuery request, CancellationToken ct)
    {
        var query = context.SurfaceTreatmentItem.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<SurfaceTreatmentItemRecordDto>.Success(dto)
            : Result<SurfaceTreatmentItemRecordDto>.Failure("SurfaceTreatmentItem record not found.");
    }
}