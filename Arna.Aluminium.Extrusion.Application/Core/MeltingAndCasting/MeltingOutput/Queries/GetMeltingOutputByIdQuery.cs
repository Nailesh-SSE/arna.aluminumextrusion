using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingOutput.Queries;

public record GetMeltingOutputByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<MeltingOutputRecordDto>>;

public sealed class GetMeltingOutputByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetMeltingOutputByIdQuery, Result<MeltingOutputRecordDto>>
{
    public async Task<Result<MeltingOutputRecordDto>> Handle(GetMeltingOutputByIdQuery request, CancellationToken ct)
    {
        var query = context.MeltingOutput.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new MeltingOutputRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                MeltingBatchId = e.MeltingBatchId,
                OutputType = e.OutputType,
                CastingBatchId = e.CastingBatchId,
                ItemId = e.ItemId,
                Quantity = e.Quantity,
                UomId = e.UomId,
                Weight = e.Weight,
                OutputDateTime = e.OutputDateTime,
                ReasonCodeId = e.ReasonCodeId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<MeltingOutputRecordDto>.Success(dto)
            : Result<MeltingOutputRecordDto>.Failure("MeltingOutput record not found.");
    }
}