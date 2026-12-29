using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Queries;

public record GetAllMeltingChemicalCompositionRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<MeltingChemicalCompositionRecordDto>>;

public sealed class GetAllMeltingChemicalCompositionRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllMeltingChemicalCompositionRecordsQuery, List<MeltingChemicalCompositionRecordDto>>
{
    public async Task<List<MeltingChemicalCompositionRecordDto>> Handle(GetAllMeltingChemicalCompositionRecordsQuery request, CancellationToken ct)
    {
        var query = context.MeltingChemicalComposition.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new MeltingChemicalCompositionRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                MeltingBatchId = e.MeltingBatchId,
                SampleNo = e.SampleNo,
                ChemicalKey = e.ChemicalKey,
                ChemicalValue = e.ChemicalValue,
                UomId = e.UomId,
                LowerLimit = e.LowerLimit,
                UpperLimit = e.UpperLimit,
                IsWithinSpecification = e.IsWithinSpecification,
                TestedByUserId = e.TestedByUserId,
                TestedOn = e.TestedOn,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}