using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Queries;

public record GetAgeingBatchByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<AgeingBatchRecordDto>>;

public sealed class GetAgeingBatchByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAgeingBatchByIdQuery, Result<AgeingBatchRecordDto>>
{
    public async Task<Result<AgeingBatchRecordDto>> Handle(GetAgeingBatchByIdQuery request, CancellationToken ct)
    {
        var query = context.AgeingBatch.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new AgeingBatchRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                Code = e.Code,
                FurnaceId = e.FurnaceId,
                ChargeDate = e.ChargeDate,
                ChargeShiftId = e.ChargeShiftId,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                StatusId = e.StatusId,
                AgeingPlanId = e.AgeingPlanId,
                TargetTemperature = e.TargetTemperature,
                TargetSoakTimeMinutes = e.TargetSoakTimeMinutes,
                ActualPeakTemperature = e.ActualPeakTemperature,
                ActualSoakTimeMinutes = e.ActualSoakTimeMinutes,
                OperatorUserId = e.OperatorUserId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<AgeingBatchRecordDto>.Success(dto)
            : Result<AgeingBatchRecordDto>.Failure("AgeingBatch record not found.");
    }
}