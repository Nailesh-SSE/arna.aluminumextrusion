using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;

public record CreateQualityParameterCommand(CreateQualityParameterDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateQualityParameterCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateQualityParameterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateQualityParameterCommand request, CancellationToken ct)
    {
        var (ok, hoId, err) = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!ok) return Result<int>.Failure(err);

        var code = request.Dto.ParameterCode.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(request.Dto.ParameterName))
            return Result<int>.Failure("Parameter code and name are required.");

        if (await context.QualityParameterMaster.AsNoTracking().AnyAsync(p => p.PlantId == request.PlantId && p.ParameterCode == code && !p.IsDelete, ct))
            return Result<int>.Failure($"Quality parameter '{code}' already exists in this plant.");

        var entity = new Domain.Entities.Core.QualityParameterMaster
        {
            CompanyId = hoId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            ParameterCode = code,
            ParameterName = request.Dto.ParameterName.Trim(),
            ParameterType = string.IsNullOrWhiteSpace(request.Dto.ParameterType) ? "NUMERIC" : request.Dto.ParameterType.Trim().ToUpperInvariant(),
            DefaultUomId = request.Dto.DefaultUomId,
            Description = request.Dto.Description,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow
        };
        context.QualityParameterMaster.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, $"Quality parameter '{code}' created.");
    }
}
