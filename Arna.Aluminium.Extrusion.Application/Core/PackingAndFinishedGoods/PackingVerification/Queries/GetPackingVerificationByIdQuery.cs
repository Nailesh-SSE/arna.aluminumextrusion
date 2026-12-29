using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Queries;

public record GetPackingVerificationByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<PackingVerificationRecordDto>>;

public sealed class GetPackingVerificationByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPackingVerificationByIdQuery, Result<PackingVerificationRecordDto>>
{
    public async Task<Result<PackingVerificationRecordDto>> Handle(GetPackingVerificationByIdQuery request, CancellationToken ct)
    {
        var query = context.PackingVerification.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<PackingVerificationRecordDto>.Success(dto)
            : Result<PackingVerificationRecordDto>.Failure("PackingVerification record not found.");
    }
}