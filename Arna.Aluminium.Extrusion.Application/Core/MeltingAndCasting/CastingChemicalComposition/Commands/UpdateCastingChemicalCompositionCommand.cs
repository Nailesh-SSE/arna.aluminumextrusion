using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Commands;

public record UpdateCastingChemicalCompositionCommand(CastingChemicalCompositionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateCastingChemicalCompositionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateCastingChemicalCompositionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateCastingChemicalCompositionCommand request, CancellationToken ct)
    {
        var entity = await context.CastingChemicalComposition
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("CastingChemicalComposition record not found in your scope.");

        entity.CastingBatchId = request.Dto.CastingBatchId;
        entity.SampleNo = request.Dto.SampleNo;
        entity.ChemicalKey = request.Dto.ChemicalKey;
        entity.ChemicalValue = request.Dto.ChemicalValue;
        entity.IsWithinSpecification = request.Dto.IsWithinSpecification;
        entity.UomId = request.Dto.UomId;
        entity.LowerLimit = request.Dto.LowerLimit;
        entity.UpperLimit = request.Dto.UpperLimit;
        entity.TestedByUserId = request.Dto.TestedByUserId;
        entity.TestedOn = request.Dto.TestedOn;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "CastingChemicalComposition updated successfully.");
    }
}