using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Commands;

public record CreateCastingRejectionCommand(CastingRejectionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateCastingRejectionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateCastingRejectionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCastingRejectionCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.CastingRejection
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            CastingBatchId = request.Dto.CastingBatchId,
            ReasonCodeId = request.Dto.ReasonCodeId,
            RejectionWeight = request.Dto.RejectionWeight,
            RejectionDate = request.Dto.RejectionDate,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.CastingRejection.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "CastingRejection created successfully.");
    }
}