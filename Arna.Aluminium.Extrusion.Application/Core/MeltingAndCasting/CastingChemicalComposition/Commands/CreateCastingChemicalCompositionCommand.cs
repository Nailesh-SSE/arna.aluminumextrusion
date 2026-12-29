using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Commands;

public record CreateCastingChemicalCompositionCommand(CastingChemicalCompositionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateCastingChemicalCompositionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateCastingChemicalCompositionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCastingChemicalCompositionCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.CastingChemicalComposition
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            CastingBatchId = request.Dto.CastingBatchId,
            SampleNo = request.Dto.SampleNo,
            ChemicalKey = request.Dto.ChemicalKey,
            ChemicalValue = request.Dto.ChemicalValue,
            IsWithinSpecification = request.Dto.IsWithinSpecification,
            UomId = request.Dto.UomId,
            LowerLimit = request.Dto.LowerLimit,
            UpperLimit = request.Dto.UpperLimit,
            TestedByUserId = request.Dto.TestedByUserId,
            TestedOn = request.Dto.TestedOn,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.CastingChemicalComposition.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "CastingChemicalComposition created successfully.");
    }
}