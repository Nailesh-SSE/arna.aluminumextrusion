using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Queries;

public record GetMeltingProcessLogByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<MeltingProcessLogRecordDto>>;

public sealed class GetMeltingProcessLogByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMeltingProcessLogByIdQuery, Result<MeltingProcessLogRecordDto>>
{
    public async Task<Result<MeltingProcessLogRecordDto>> Handle(GetMeltingProcessLogByIdQuery request, CancellationToken ct)
    {
        var query = context.MeltingProcessLog.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<MeltingProcessLogRecordDto>.Success(dto)
            : Result<MeltingProcessLogRecordDto>.Failure("MeltingProcessLog record not found.");
    }
}