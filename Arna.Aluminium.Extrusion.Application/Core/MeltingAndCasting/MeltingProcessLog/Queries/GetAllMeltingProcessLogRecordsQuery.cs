using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Queries;

public record GetAllMeltingProcessLogRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<MeltingProcessLogRecordDto>>;

public sealed class GetAllMeltingProcessLogRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllMeltingProcessLogRecordsQuery, List<MeltingProcessLogRecordDto>>
{
    public async Task<List<MeltingProcessLogRecordDto>> Handle(GetAllMeltingProcessLogRecordsQuery request, CancellationToken ct)
    {
        var query = context.MeltingProcessLog.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new MeltingProcessLogRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                MeltingBatchId = e.MeltingBatchId,
                ProcessId = e.ProcessId,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                UserId = e.UserId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}