using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingOutput.Commands;

public record CreateMeltingOutputCommand(MeltingOutputRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateMeltingOutputCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateMeltingOutputCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateMeltingOutputCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.MeltingOutput
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            MeltingBatchId = request.Dto.MeltingBatchId,
            OutputType = request.Dto.OutputType,
            CastingBatchId = request.Dto.CastingBatchId,
            ItemId = request.Dto.ItemId,
            Quantity = request.Dto.Quantity,
            UomId = request.Dto.UomId,
            Weight = request.Dto.Weight,
            OutputDateTime = request.Dto.OutputDateTime,
            ReasonCodeId = request.Dto.ReasonCodeId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.MeltingOutput.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingOutput created successfully.");
    }
}