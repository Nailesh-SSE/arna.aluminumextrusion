using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Queries;

public record GetCastingBatchByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<CastingBatchRecordDto>>;

public sealed class GetCastingBatchByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetCastingBatchByIdQuery, Result<CastingBatchRecordDto>>
{
    public async Task<Result<CastingBatchRecordDto>> Handle(GetCastingBatchByIdQuery request, CancellationToken ct)
    {
        var query = context.CastingBatch.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new CastingBatchRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BatchNo = e.BatchNo,
                MachineId = e.MachineId,
                AlloyId = e.AlloyId,
                Diameter = e.Diameter,
                Weight = e.Weight,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                OperatorUserId = e.OperatorUserId,
                StatusId = e.StatusId,
                BilletCastMasterId = e.BilletCastMasterId,
                NoOfBillets = e.NoOfBillets,
                WarehouseLocationId = e.WarehouseLocationId,
                OutputQuantity = e.OutputQuantity,
                OutputUomId = e.OutputUomId,
                LossWeight = e.LossWeight,
                OutputLotId = e.OutputLotId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<CastingBatchRecordDto>.Success(dto)
            : Result<CastingBatchRecordDto>.Failure("CastingBatch record not found.");
    }
}