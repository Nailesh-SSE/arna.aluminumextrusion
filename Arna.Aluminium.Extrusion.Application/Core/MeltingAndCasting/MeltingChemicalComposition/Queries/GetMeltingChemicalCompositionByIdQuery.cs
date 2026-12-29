using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingChemicalComposition.Queries;

public record GetMeltingChemicalCompositionByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<MeltingChemicalCompositionRecordDto>>;

public sealed class GetMeltingChemicalCompositionByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMeltingChemicalCompositionByIdQuery, Result<MeltingChemicalCompositionRecordDto>>
{
    public async Task<Result<MeltingChemicalCompositionRecordDto>> Handle(GetMeltingChemicalCompositionByIdQuery request, CancellationToken ct)
    {
        var query = context.MeltingChemicalComposition.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<MeltingChemicalCompositionRecordDto>.Success(dto)
            : Result<MeltingChemicalCompositionRecordDto>.Failure("MeltingChemicalComposition record not found.");
    }
}