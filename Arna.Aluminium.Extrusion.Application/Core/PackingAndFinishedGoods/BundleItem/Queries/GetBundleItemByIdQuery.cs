using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleItem.Queries;

public record GetBundleItemByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<BundleItemRecordDto>>;

public sealed class GetBundleItemByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBundleItemByIdQuery, Result<BundleItemRecordDto>>
{
    public async Task<Result<BundleItemRecordDto>> Handle(GetBundleItemByIdQuery request, CancellationToken ct)
    {
        var query = context.BundleItem.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new BundleItemRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BundleId = e.BundleId,
                PieceNo = e.PieceNo,
                LengthMm = e.LengthMm,
                Weight = e.Weight,
                QualityStatusId = e.QualityStatusId,
                SourceWIPBatchId = e.SourceWIPBatchId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<BundleItemRecordDto>.Success(dto)
            : Result<BundleItemRecordDto>.Failure("BundleItem record not found.");
    }
}