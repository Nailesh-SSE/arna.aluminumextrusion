using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Commands;

public record CreateQualityParameterMasterCommand(QualityParameterMasterRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityParameterMasterCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityParameterMasterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityParameterMasterCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.QualityParameterMaster
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ParameterCode = request.Dto.ParameterCode,
            ParameterName = request.Dto.ParameterName,
            ParameterType = request.Dto.ParameterType,
            DefaultUomId = request.Dto.DefaultUomId,
            Description = request.Dto.Description,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.QualityParameterMaster.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "QualityParameterMaster created successfully.");
    }
}