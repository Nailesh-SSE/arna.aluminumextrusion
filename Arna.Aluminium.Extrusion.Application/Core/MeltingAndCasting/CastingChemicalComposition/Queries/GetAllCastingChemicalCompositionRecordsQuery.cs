using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Queries;

public record GetAllCastingChemicalCompositionRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<CastingChemicalCompositionRecordDto>>;

public sealed class GetAllCastingChemicalCompositionRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllCastingChemicalCompositionRecordsQuery, List<CastingChemicalCompositionRecordDto>>
{
    public async Task<List<CastingChemicalCompositionRecordDto>> Handle(GetAllCastingChemicalCompositionRecordsQuery request, CancellationToken ct)
    {
        var query = context.CastingChemicalComposition.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new CastingChemicalCompositionRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                CastingBatchId = e.CastingBatchId,
                SampleNo = e.SampleNo,
                ChemicalKey = e.ChemicalKey,
                ChemicalValue = e.ChemicalValue,
                IsWithinSpecification = e.IsWithinSpecification,
                UomId = e.UomId,
                LowerLimit = e.LowerLimit,
                UpperLimit = e.UpperLimit,
                TestedByUserId = e.TestedByUserId,
                TestedOn = e.TestedOn,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}