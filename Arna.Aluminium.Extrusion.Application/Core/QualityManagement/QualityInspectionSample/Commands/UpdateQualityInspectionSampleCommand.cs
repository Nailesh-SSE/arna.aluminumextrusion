using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Commands;

public record UpdateQualityInspectionSampleCommand(QualityInspectionSampleRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityInspectionSampleCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityInspectionSampleCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityInspectionSampleCommand request, CancellationToken ct)
    {
        var entity = await context.QualityInspectionSample
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityInspectionSample record not found in your scope.");

        entity.QualityCheckId = request.Dto.QualityCheckId;
        entity.SampleNo = request.Dto.SampleNo;
        entity.SampleIdentifier = request.Dto.SampleIdentifier;
        entity.Quantity = request.Dto.Quantity;
        entity.UomId = request.Dto.UomId;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityInspectionSample updated successfully.");
    }
}