using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Queries;

public record GetAllBatchGenealogyRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<BatchGenealogyRecordDto>>;

public sealed class GetAllBatchGenealogyRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllBatchGenealogyRecordsQuery, List<BatchGenealogyRecordDto>>
{
    public async Task<List<BatchGenealogyRecordDto>> Handle(GetAllBatchGenealogyRecordsQuery request, CancellationToken ct)
    {
        var query = context.BatchGenealogy.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new BatchGenealogyRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ParentBatchId = e.ParentBatchId,
                ChildBatchId = e.ChildBatchId,
                GenealogyType = e.GenealogyType,
                ProductionOperationId = e.ProductionOperationId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                TransactionDateTime = e.TransactionDateTime,
                PerformedByUserId = e.PerformedByUserId,
                EventKey = e.EventKey,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}