using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Commands;

public record CreateBarcodeLabelCommand(BarcodeLabelRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateBarcodeLabelCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBarcodeLabelCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBarcodeLabelCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.BarcodeLabel
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            BarcodeType = request.Dto.BarcodeType,
            BarcodeValue = request.Dto.BarcodeValue,
            EntityType = request.Dto.EntityType,
            EntityId = request.Dto.EntityId,
            LabelType = request.Dto.LabelType,
            PrintedOn = request.Dto.PrintedOn,
            PrintStatus = request.Dto.PrintStatus,
            IsPrimary = request.Dto.IsPrimary,
            EntityReferenceNo = request.Dto.EntityReferenceNo,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.BarcodeLabel.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "BarcodeLabel created successfully.");
    }
}