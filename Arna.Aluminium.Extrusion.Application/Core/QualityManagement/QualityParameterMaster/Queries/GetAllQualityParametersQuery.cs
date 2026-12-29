using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Queries;

public record GetAllQualityParametersQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityParameterMasterDto>>;

public sealed class GetAllQualityParametersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityParametersQuery, List<QualityParameterMasterDto>>
{
    public async Task<List<QualityParameterMasterDto>> Handle(GetAllQualityParametersQuery request, CancellationToken ct)
    {
        var query = context.QualityParameterMaster.AsNoTracking().Where(p => !p.IsDelete);
        if (request.CompanyId > 0) query = query.Where(p => p.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(p => p.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(p => p.PlantId == request.PlantId);

        return await query.OrderBy(p => p.ParameterCode)
            .Select(p => new QualityParameterMasterDto
            {
                Id = p.Id,
                ParameterCode = p.ParameterCode,
                ParameterName = p.ParameterName,
                ParameterType = p.ParameterType,
                DefaultUomId = p.DefaultUomId,
                Description = p.Description,
                IsActive = p.IsActive
            }).Take(200).ToListAsync(ct);
    }
}
