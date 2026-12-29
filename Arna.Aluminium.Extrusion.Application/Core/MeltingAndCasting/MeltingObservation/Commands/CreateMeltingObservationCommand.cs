using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Commands;

public record CreateMeltingObservationCommand(MeltingObservationRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateMeltingObservationCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateMeltingObservationCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateMeltingObservationCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.MeltingObservation
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            MeltingBatchId = request.Dto.MeltingBatchId,
            ObservationCode = request.Dto.ObservationCode,
            ObservationValue = request.Dto.ObservationValue,
            UomId = request.Dto.UomId,
            ObservedAt = request.Dto.ObservedAt,
            ObservedByUserId = request.Dto.ObservedByUserId,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.MeltingObservation.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingObservation created successfully.");
    }
}