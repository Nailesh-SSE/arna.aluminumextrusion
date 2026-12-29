using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;

public record CreateMeltingChemicalCompositionCommand(MeltingChemicalCompositionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateMeltingChemicalCompositionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateMeltingChemicalCompositionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateMeltingChemicalCompositionCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.MeltingChemicalComposition
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            MeltingBatchId = request.Dto.MeltingBatchId,
            SampleNo = request.Dto.SampleNo,
            ChemicalKey = request.Dto.ChemicalKey,
            ChemicalValue = request.Dto.ChemicalValue,
            UomId = request.Dto.UomId,
            LowerLimit = request.Dto.LowerLimit,
            UpperLimit = request.Dto.UpperLimit,
            IsWithinSpecification = request.Dto.IsWithinSpecification,
            TestedByUserId = request.Dto.TestedByUserId,
            TestedOn = request.Dto.TestedOn,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.MeltingChemicalComposition.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingChemicalComposition created successfully.");
    }
}