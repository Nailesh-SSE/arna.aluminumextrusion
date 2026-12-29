using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Commands;

public record UpdatePackingVerificationCommand(PackingVerificationRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdatePackingVerificationCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdatePackingVerificationCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdatePackingVerificationCommand request, CancellationToken ct)
    {
        var entity = await context.PackingVerification
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("PackingVerification record not found in your scope.");

        entity.BundleId = request.Dto.BundleId;
        entity.VerifiedByUserId = request.Dto.VerifiedByUserId;
        entity.VerifiedOn = request.Dto.VerifiedOn;
        entity.ResultStatus = request.Dto.ResultStatus;
        entity.VerifiedQuantity = request.Dto.VerifiedQuantity;
        entity.VerifiedWeight = request.Dto.VerifiedWeight;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingVerification updated successfully.");
    }
}