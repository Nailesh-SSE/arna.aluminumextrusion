using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;

public record VerifyBundleCommand(VerifyBundleDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class VerifyBundleCommandHandler(IApplicationDbContext context)
    : IRequestHandler<VerifyBundleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(VerifyBundleCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var resultCode = (dto.ResultStatus ?? string.Empty).Trim().ToUpperInvariant();
        if (resultCode is not ("PASS" or "FAIL" or "HOLD")) return Result<int>.Failure("ResultStatus must be PASS, FAIL, or HOLD.");

        var bundle = await context.Bundle.FirstOrDefaultAsync(b => b.Id == dto.BundleId && b.BranchId == request.BranchId && b.PlantId == request.PlantId && !b.IsDelete, ct);
        if (bundle == null) return Result<int>.Failure("Bundle not found in your scope.");

        var target = resultCode == "PASS" ? StatusConstants.Codes.Verified : StatusConstants.Codes.Hold;
        bundle.StatusId = await DownstreamScopeHelper.ResolveStatusIdAsync(context, request.BranchId, StatusConstants.Groups.Bundle, target, ct);
        bundle.UpdatedBy = request.UserId;
        bundle.UpdatedOn = DateTime.UtcNow;

        var v = new Domain.Entities.Core.PackingVerification
        {
            CompanyId = bundle.CompanyId, BranchId = bundle.BranchId, PlantId = bundle.PlantId,
            BundleId = bundle.Id, VerifiedByUserId = request.UserId, VerifiedOn = DateTime.UtcNow,
            ResultStatus = resultCode, VerifiedQuantity = dto.VerifiedQuantity ?? bundle.Quantity, VerifiedWeight = dto.VerifiedWeight ?? bundle.GrossWeight,
            IsActive = true, IsDelete = false, CreatedBy = request.UserId, CreatedOn = DateTime.UtcNow, UpdatedBy = request.UserId, UpdatedOn = DateTime.UtcNow
        };
        context.PackingVerification.Add(v);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(v.Id, $"Bundle {bundle.BundleNo} verification recorded as {resultCode}.");
    }
}
