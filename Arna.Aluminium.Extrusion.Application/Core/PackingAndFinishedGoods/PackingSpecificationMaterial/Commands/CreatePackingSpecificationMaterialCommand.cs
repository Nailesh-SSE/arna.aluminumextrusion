using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Commands;

public record CreatePackingSpecificationMaterialCommand(PackingSpecificationMaterialRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingSpecificationMaterialCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingSpecificationMaterialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingSpecificationMaterialCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.PackingSpecificationMaterial
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            PackingSpecificationId = request.Dto.PackingSpecificationId,
            PackingMaterialId = request.Dto.PackingMaterialId,
            SequenceNo = request.Dto.SequenceNo,
            QuantityPerBundle = request.Dto.QuantityPerBundle,
            UomId = request.Dto.UomId,
            IsMandatory = request.Dto.IsMandatory,
            MaterialInstruction = request.Dto.MaterialInstruction,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.PackingSpecificationMaterial.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingSpecificationMaterial created successfully.");
    }
}