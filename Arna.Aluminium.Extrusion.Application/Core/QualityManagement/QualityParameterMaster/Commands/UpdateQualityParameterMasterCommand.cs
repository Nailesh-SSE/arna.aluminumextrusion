using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Commands;

public record UpdateQualityParameterMasterCommand(QualityParameterMasterRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateQualityParameterMasterCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateQualityParameterMasterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateQualityParameterMasterCommand request, CancellationToken ct)
    {
        var entity = await context.QualityParameterMaster
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("QualityParameterMaster record not found in your scope.");

        entity.ParameterCode = request.Dto.ParameterCode;
        entity.ParameterName = request.Dto.ParameterName;
        entity.ParameterType = request.Dto.ParameterType;
        entity.DefaultUomId = request.Dto.DefaultUomId;
        entity.Description = request.Dto.Description;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityParameterMaster updated successfully.");
    }
}