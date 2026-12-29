using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingTypeMaterial.Commands;

public record CreatePackingTypeMaterialCommand(PackingTypeMaterialRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingTypeMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingTypeMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingTypeMaterialCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.PackingTypeMaterial
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            PackingTypeId = request.Dto.PackingTypeId,
            PackingMaterialId = request.Dto.PackingMaterialId,
            SequenceNo = request.Dto.SequenceNo,
            StandardQuantity = request.Dto.StandardQuantity,
            UomId = request.Dto.UomId,
            IsMandatory = request.Dto.IsMandatory,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.PackingTypeMaterial.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingTypeMaterial created successfully.");
    }
}