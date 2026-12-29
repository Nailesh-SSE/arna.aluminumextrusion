using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Queries;

public record GetCastingChemicalCompositionByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<CastingChemicalCompositionRecordDto>>;

public sealed class GetCastingChemicalCompositionByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetCastingChemicalCompositionByIdQuery, Result<CastingChemicalCompositionRecordDto>>
{
    public async Task<Result<CastingChemicalCompositionRecordDto>> Handle(GetCastingChemicalCompositionByIdQuery request, CancellationToken ct)
    {
        var query = context.CastingChemicalComposition.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<CastingChemicalCompositionRecordDto>.Success(dto)
            : Result<CastingChemicalCompositionRecordDto>.Failure("CastingChemicalComposition record not found.");
    }
}