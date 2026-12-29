using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Commands;

public record UpdateMeltingChemicalCompositionCommand(MeltingChemicalCompositionRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class UpdateMeltingChemicalCompositionCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateMeltingChemicalCompositionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateMeltingChemicalCompositionCommand request, CancellationToken ct)
    {
        var entity = await context.MeltingChemicalComposition
            .FirstOrDefaultAsync(e => e.Id == request.Dto.Id && e.BranchId == request.BranchId && e.PlantId == request.PlantId && !e.IsDelete, ct);
        if (entity == null)
            return Result<int>.Failure("MeltingChemicalComposition record not found in your scope.");

        entity.MeltingBatchId = request.Dto.MeltingBatchId;
        entity.SampleNo = request.Dto.SampleNo;
        entity.ChemicalKey = request.Dto.ChemicalKey;
        entity.ChemicalValue = request.Dto.ChemicalValue;
        entity.UomId = request.Dto.UomId;
        entity.LowerLimit = request.Dto.LowerLimit;
        entity.UpperLimit = request.Dto.UpperLimit;
        entity.IsWithinSpecification = request.Dto.IsWithinSpecification;
        entity.TestedByUserId = request.Dto.TestedByUserId;
        entity.TestedOn = request.Dto.TestedOn;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.UserId;
        entity.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "MeltingChemicalComposition updated successfully.");
    }
}