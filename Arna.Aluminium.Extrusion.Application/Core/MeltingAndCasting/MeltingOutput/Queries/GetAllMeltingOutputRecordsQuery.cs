using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingOutput.Queries;

public record GetAllMeltingOutputRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<MeltingOutputRecordDto>>;

public sealed class GetAllMeltingOutputRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllMeltingOutputRecordsQuery, List<MeltingOutputRecordDto>>
{
    public async Task<List<MeltingOutputRecordDto>> Handle(GetAllMeltingOutputRecordsQuery request, CancellationToken ct)
    {
        var query = context.MeltingOutput.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new MeltingOutputRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                MeltingBatchId = e.MeltingBatchId,
                OutputType = e.OutputType,
                CastingBatchId = e.CastingBatchId,
                ItemId = e.ItemId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                OutputDateTime = e.OutputDateTime,
                ReasonCodeId = e.ReasonCodeId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}