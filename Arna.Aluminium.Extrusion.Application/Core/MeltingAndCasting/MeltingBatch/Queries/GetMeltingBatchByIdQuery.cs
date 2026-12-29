using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Queries;

public record GetMeltingBatchByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<MeltingBatchRecordDto>>;

public sealed class GetMeltingBatchByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMeltingBatchByIdQuery, Result<MeltingBatchRecordDto>>
{
    public async Task<Result<MeltingBatchRecordDto>> Handle(GetMeltingBatchByIdQuery request, CancellationToken ct)
    {
        var query = context.MeltingBatch.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new MeltingBatchRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                MachineId = e.MachineId,
                Code = e.Code,
                HeatNo = e.HeatNo,
                TargetAlloyId = e.TargetAlloyId,
                ActualAlloyId = e.ActualAlloyId,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                OperatorUserId = e.OperatorUserId,
                SupervisorUserId = e.SupervisorUserId,
                TotalInputWeight = e.TotalInputWeight,
                TotalOutputWeight = e.TotalOutputWeight,
                RejectedWeight = e.RejectedWeight,
                StatusId = e.StatusId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<MeltingBatchRecordDto>.Success(dto)
            : Result<MeltingBatchRecordDto>.Failure("MeltingBatch record not found.");
    }
}