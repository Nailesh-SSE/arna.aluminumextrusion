using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlan.Queries;

public record GetAllQualityPlanRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityPlanRecordDto>>;

public sealed class GetAllQualityPlanRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityPlanRecordsQuery, List<QualityPlanRecordDto>>
{
    public async Task<List<QualityPlanRecordDto>> Handle(GetAllQualityPlanRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityPlan.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new QualityPlanRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                QualityPlanCode = e.QualityPlanCode,
                ProfileId = e.ProfileId,
                CustomerId = e.CustomerId,
                VersionNo = e.VersionNo,
                EffectiveFrom = e.EffectiveFrom,
                EffectiveTo = e.EffectiveTo,
                StatusId = e.StatusId,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}