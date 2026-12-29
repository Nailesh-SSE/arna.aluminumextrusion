using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Commands;

public record CreateBilletCastMasterCommand(BilletCastMasterRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateBilletCastMasterCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBilletCastMasterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBilletCastMasterCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.BilletCastMaster
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BilletCode = request.Dto.BilletCode,
            AlloyId = request.Dto.AlloyId,
            DiameterMm = request.Dto.DiameterMm,
            StandardLengthMm = request.Dto.StandardLengthMm,
            Description = request.Dto.Description,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.BilletCastMaster.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BilletCastMaster created successfully.");
    }
}