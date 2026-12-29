using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Queries;

public record GetAllQualityParameterMasterRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityParameterMasterRecordDto>>;

public sealed class GetAllQualityParameterMasterRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityParameterMasterRecordsQuery, List<QualityParameterMasterRecordDto>>
{
    public async Task<List<QualityParameterMasterRecordDto>> Handle(GetAllQualityParameterMasterRecordsQuery request, CancellationToken ct)
    {
        var query = context.QualityParameterMaster.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
            .Select(e => new QualityParameterMasterRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                ParameterCode = e.ParameterCode,
                ParameterName = e.ParameterName,
                ParameterType = e.ParameterType,
                DefaultUomId = e.DefaultUomId,
                Description = e.Description,
                IsActive = e.IsActive
            }).Take(500).ToListAsync(ct);
    }
}