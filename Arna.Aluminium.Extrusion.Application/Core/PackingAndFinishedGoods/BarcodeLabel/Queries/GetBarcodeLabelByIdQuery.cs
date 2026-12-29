using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Queries;

public record GetBarcodeLabelByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<BarcodeLabelRecordDto>>;

public sealed class GetBarcodeLabelByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBarcodeLabelByIdQuery, Result<BarcodeLabelRecordDto>>
{
    public async Task<Result<BarcodeLabelRecordDto>> Handle(GetBarcodeLabelByIdQuery request, CancellationToken ct)
    {
        var query = context.BarcodeLabel.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new BarcodeLabelRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                BarcodeType = e.BarcodeType,
                BarcodeValue = e.BarcodeValue,
                EntityType = e.EntityType,
                EntityId = e.EntityId,
                LabelType = e.LabelType,
                PrintedOn = e.PrintedOn,
                PrintStatus = e.PrintStatus,
                IsPrimary = e.IsPrimary,
                EntityReferenceNo = e.EntityReferenceNo,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<BarcodeLabelRecordDto>.Success(dto)
            : Result<BarcodeLabelRecordDto>.Failure("BarcodeLabel record not found.");
    }
}