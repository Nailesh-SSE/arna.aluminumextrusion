using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Queries;

public record GetAllMeltingBatchRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<MeltingBatchRecordDto>>;

public sealed class GetAllMeltingBatchRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllMeltingBatchRecordsQuery, List<MeltingBatchRecordDto>>
{
    public async Task<List<MeltingBatchRecordDto>> Handle(GetAllMeltingBatchRecordsQuery request, CancellationToken ct)
    {
        var query = context.MeltingBatch.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}