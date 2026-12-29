using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrder.Commands;

public record CreatePackingOrderRecordCommand(PackingOrderRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreatePackingOrderRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreatePackingOrderRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePackingOrderRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.PackingOrder
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            PackingOrderNo = request.Dto.PackingOrderNo,
            SalesOrderId = request.Dto.SalesOrderId,
            ProductionOrderId = request.Dto.ProductionOrderId,
            StatusId = request.Dto.StatusId,
            PlannedDate = request.Dto.PlannedDate,
            RequestKey = request.Dto.RequestKey,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.PackingOrder.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "PackingOrder created successfully.");
    }
}