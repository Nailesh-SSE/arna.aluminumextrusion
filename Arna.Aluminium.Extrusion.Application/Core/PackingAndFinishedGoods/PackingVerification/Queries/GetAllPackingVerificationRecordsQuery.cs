using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Queries;

public record GetAllPackingVerificationRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<PackingVerificationRecordDto>>;

public sealed class GetAllPackingVerificationRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllPackingVerificationRecordsQuery, List<PackingVerificationRecordDto>>
{
    public async Task<List<PackingVerificationRecordDto>> Handle(GetAllPackingVerificationRecordsQuery request, CancellationToken ct)
    {
        var query = context.PackingVerification.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new PackingVerificationRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BundleId = e.BundleId,
                VerifiedByUserId = e.VerifiedByUserId,
                VerifiedOn = e.VerifiedOn,
                ResultStatus = e.ResultStatus,
                VerifiedQuantity = e.VerifiedQuantity,
                VerifiedWeight = e.VerifiedWeight,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}