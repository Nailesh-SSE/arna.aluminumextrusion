using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;

public record RecordMeltingChemistryCommand(
    RecordMeltingChemistryDto Dto,
    int BranchId,
    int PlantId,
    int UserId) : IRequest<Result<int>>;

public sealed class RecordMeltingChemistryCommandHandler(IApplicationDbContext context)
    : IRequestHandler<RecordMeltingChemistryCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RecordMeltingChemistryCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (string.IsNullOrWhiteSpace(dto.SampleNo) || string.IsNullOrWhiteSpace(dto.ChemicalKey))
            return Result<int>.Failure("Sample number and chemical element key are required.");

        var batch = await context.MeltingBatch.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == dto.MeltingBatchId && m.BranchId == request.BranchId && m.PlantId == request.PlantId && !m.IsDelete, ct);
        if (batch == null)
            return Result<int>.Failure("Melting batch not found in your scope.");

        var sampleNo = dto.SampleNo.Trim();
        var key = dto.ChemicalKey.Trim().ToUpperInvariant();

        var exists = await context.MeltingChemicalComposition.AsNoTracking()
            .AnyAsync(c => c.MeltingBatchId == batch.Id && c.SampleNo == sampleNo && c.ChemicalKey == key && !c.IsDelete, ct);
        if (exists)
            return Result<int>.Failure($"Duplicate chemical element '{key}' for sample '{sampleNo}' in this heat.");

        bool withinSpec = (!dto.LowerLimit.HasValue || dto.ChemicalValue >= dto.LowerLimit.Value)
                       && (!dto.UpperLimit.HasValue || dto.ChemicalValue <= dto.UpperLimit.Value);

        var row = new Domain.Entities.Core.MeltingChemicalComposition
        {
            CompanyId = batch.CompanyId,
            BranchId = batch.BranchId,
            PlantId = batch.PlantId,
            MeltingBatchId = batch.Id,
            SampleNo = sampleNo,
            ChemicalKey = key,
            ChemicalValue = dto.ChemicalValue,
            UomId = dto.UomId,
            LowerLimit = dto.LowerLimit,
            UpperLimit = dto.UpperLimit,
            IsWithinSpecification = withinSpec,
            TestedByUserId = request.UserId,
            TestedOn = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };
        context.MeltingChemicalComposition.Add(row);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(row.Id, withinSpec
            ? $"Chemistry {key}={dto.ChemicalValue} recorded (Within Spec)."
            : $"Chemistry {key}={dto.ChemicalValue} recorded (OUT OF SPEC).");
    }
}
