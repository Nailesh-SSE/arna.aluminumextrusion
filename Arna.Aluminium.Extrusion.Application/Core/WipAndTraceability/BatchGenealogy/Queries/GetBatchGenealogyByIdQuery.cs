using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Queries;

public record GetBatchGenealogyByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<BatchGenealogyRecordDto>>;

public sealed class GetBatchGenealogyByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBatchGenealogyByIdQuery, Result<BatchGenealogyRecordDto>>
{
    public async Task<Result<BatchGenealogyRecordDto>> Handle(GetBatchGenealogyByIdQuery request, CancellationToken ct)
    {
        var query = context.BatchGenealogy.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<BatchGenealogyRecordDto>.Success(dto)
            : Result<BatchGenealogyRecordDto>.Failure("BatchGenealogy record not found.");
    }
}