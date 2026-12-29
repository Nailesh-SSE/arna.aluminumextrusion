using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Queries;

public record GetHomogenizationBatchByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<HomogenizationBatchRecordDto>>;

public sealed class GetHomogenizationBatchByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetHomogenizationBatchByIdQuery, Result<HomogenizationBatchRecordDto>>
{
    public async Task<Result<HomogenizationBatchRecordDto>> Handle(GetHomogenizationBatchByIdQuery request, CancellationToken ct)
    {
        var query = context.HomogenizationBatch.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new HomogenizationBatchRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BatchNo = e.BatchNo,
                FurnaceMachineProcessId = e.FurnaceMachineProcessId,
                TargetTemperature = e.TargetTemperature,
                TargetSoakTimeMinutes = e.TargetSoakTimeMinutes,
                ActualPeakTemperature = e.ActualPeakTemperature,
                ActualSoakTimeMinutes = e.ActualSoakTimeMinutes,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                OperatorUserId = e.OperatorUserId,
                StatusId = e.StatusId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<HomogenizationBatchRecordDto>.Success(dto)
            : Result<HomogenizationBatchRecordDto>.Failure("HomogenizationBatch record not found.");
    }
}