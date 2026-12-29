using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatchItem.Queries;

public record GetHomogenizationBatchItemByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<HomogenizationBatchItemRecordDto>>;

public sealed class GetHomogenizationBatchItemByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetHomogenizationBatchItemByIdQuery, Result<HomogenizationBatchItemRecordDto>>
{
    public async Task<Result<HomogenizationBatchItemRecordDto>> Handle(GetHomogenizationBatchItemByIdQuery request, CancellationToken ct)
    {
        var query = context.HomogenizationBatchItem.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new HomogenizationBatchItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                HomogenizationBatchId = e.HomogenizationBatchId,
                CastingBatchId = e.CastingBatchId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                WarehouseLocationId = e.WarehouseLocationId,
                OutputWeight = e.OutputWeight,
                LossWeight = e.LossWeight,
                OutputLotId = e.OutputLotId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<HomogenizationBatchItemRecordDto>.Success(dto)
            : Result<HomogenizationBatchItemRecordDto>.Failure("HomogenizationBatchItem record not found.");
    }
}