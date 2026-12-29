using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Queries;

public record GetAllQualityPlansQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<QualityPlanDto>>;

public sealed class GetAllQualityPlansQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllQualityPlansQuery, List<QualityPlanDto>>
{
    public async Task<List<QualityPlanDto>> Handle(GetAllQualityPlansQuery request, CancellationToken ct)
    {
        var query = context.QualityPlan.AsNoTracking().Where(q => !q.IsDelete);
        if (request.CompanyId > 0) query = query.Where(q => q.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(q => q.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(q => q.PlantId == request.PlantId);

        return await (from q in query
                      join st in context.StatusMaster.AsNoTracking() on q.StatusId equals st.Id into stg
                      from st in stg.DefaultIfEmpty()
                      orderby q.Id descending
                      select new QualityPlanDto
                      {
                          Id = q.Id,
                          QualityPlanCode = q.QualityPlanCode,
                          ProfileId = q.ProfileId,
                          CustomerId = q.CustomerId,
                          VersionNo = q.VersionNo,
                          EffectiveFrom = q.EffectiveFrom,
                          EffectiveTo = q.EffectiveTo,
                          StatusId = q.StatusId,
                          StatusCode = st != null ? st.StatusCode : string.Empty
                      }).Take(200).ToListAsync(ct);
    }
}
