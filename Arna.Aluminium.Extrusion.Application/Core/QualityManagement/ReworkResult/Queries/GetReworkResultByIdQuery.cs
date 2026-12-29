using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkResult.Queries;

public record GetReworkResultByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<ReworkResultRecordDto>>;

public sealed class GetReworkResultByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetReworkResultByIdQuery, Result<ReworkResultRecordDto>>
{
    public async Task<Result<ReworkResultRecordDto>> Handle(GetReworkResultByIdQuery request, CancellationToken ct)
    {
        var query = context.ReworkResult.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<ReworkResultRecordDto>.Success(dto)
            : Result<ReworkResultRecordDto>.Failure("ReworkResult record not found.");
    }
}