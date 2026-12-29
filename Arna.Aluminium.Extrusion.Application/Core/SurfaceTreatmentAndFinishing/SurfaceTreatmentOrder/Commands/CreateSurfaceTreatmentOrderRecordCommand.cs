using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;

public record CreateSurfaceTreatmentOrderRecordCommand(SurfaceTreatmentOrderRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateSurfaceTreatmentOrderRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateSurfaceTreatmentOrderRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSurfaceTreatmentOrderRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.SurfaceTreatmentOrder
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            OrderNo = request.Dto.OrderNo,
            SalesOrderId = request.Dto.SalesOrderId,
            FinishMasterId = request.Dto.FinishMasterId,
            TreatmentMasterId = request.Dto.TreatmentMasterId,
            VendorSupplierId = request.Dto.VendorSupplierId,
            StatusId = request.Dto.StatusId,
            ProductionOperationId = request.Dto.ProductionOperationId,
            RequiredDate = request.Dto.RequiredDate,
            OperatorUserId = request.Dto.OperatorUserId,
            IsOutsourced = request.Dto.IsOutsourced,
            RequestKey = request.Dto.RequestKey,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.SurfaceTreatmentOrder.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "SurfaceTreatmentOrder created successfully.");
    }
}