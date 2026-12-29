using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkResult.Queries;

public record GetAllReworkResultRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<ReworkResultRecordDto>>;

public sealed class GetAllReworkResultRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllReworkResultRecordsQuery, List<ReworkResultRecordDto>>
{
    public async Task<List<ReworkResultRecordDto>> Handle(GetAllReworkResultRecordsQuery request, CancellationToken ct)
    {
        var query = context.ReworkResult.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new ReworkResultRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ReworkOrderId = e.ReworkOrderId,
                CompletionDate = e.CompletionDate,
                GoodQuantity = e.GoodQuantity,
                RejectedQuantity = e.RejectedQuantity,
                CompletedByUserId = e.CompletedByUserId,
                GoodWeight = e.GoodWeight,
                RejectedWeight = e.RejectedWeight,
                OutputWIPBatchId = e.OutputWIPBatchId,
                ProductionRejectionId = e.ProductionRejectionId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}