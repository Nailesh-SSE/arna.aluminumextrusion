using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BarcodeLabel.Queries;

public record GetAllBarcodeLabelRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<BarcodeLabelRecordDto>>;

public sealed class GetAllBarcodeLabelRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllBarcodeLabelRecordsQuery, List<BarcodeLabelRecordDto>>
{
    public async Task<List<BarcodeLabelRecordDto>> Handle(GetAllBarcodeLabelRecordsQuery request, CancellationToken ct)
    {
        var query = context.BarcodeLabel.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}