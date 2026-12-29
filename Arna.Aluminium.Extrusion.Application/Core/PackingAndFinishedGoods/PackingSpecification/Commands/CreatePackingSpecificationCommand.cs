using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;

public record CreatePackingSpecificationCommand(PackingSpecificationRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingSpecificationCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingSpecificationCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingSpecificationCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.PackingSpecification
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            PackingSpecificationCode = request.Dto.PackingSpecificationCode,
            PackingSpecificationName = request.Dto.PackingSpecificationName,
            CustomerId = request.Dto.CustomerId,
            ItemId = request.Dto.ItemId,
            ProfileId = request.Dto.ProfileId,
            PackingTypeId = request.Dto.PackingTypeId,
            PackingBasis = request.Dto.PackingBasis,
            BundleQuantity = request.Dto.BundleQuantity,
            BundleQuantityUomId = request.Dto.BundleQuantityUomId,
            LabelRequired = request.Dto.LabelRequired,
            LabelInstruction = request.Dto.LabelInstruction,
            SpecialInstruction = request.Dto.SpecialInstruction,
            EffectiveFrom = request.Dto.EffectiveFrom,
            EffectiveTo = request.Dto.EffectiveTo,
            IsDefault = request.Dto.IsDefault,
            StatusId = request.Dto.StatusId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.PackingSpecification.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingSpecification created successfully.");
    }
}