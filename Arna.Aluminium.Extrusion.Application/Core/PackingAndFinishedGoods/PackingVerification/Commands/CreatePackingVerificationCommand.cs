using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingVerification.Commands;

public record CreatePackingVerificationCommand(PackingVerificationRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingVerificationCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingVerificationCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingVerificationCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.PackingVerification
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BundleId = request.Dto.BundleId,
            VerifiedByUserId = request.Dto.VerifiedByUserId,
            VerifiedOn = request.Dto.VerifiedOn,
            ResultStatus = request.Dto.ResultStatus,
            VerifiedQuantity = request.Dto.VerifiedQuantity,
            VerifiedWeight = request.Dto.VerifiedWeight,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.PackingVerification.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingVerification created successfully.");
    }
}