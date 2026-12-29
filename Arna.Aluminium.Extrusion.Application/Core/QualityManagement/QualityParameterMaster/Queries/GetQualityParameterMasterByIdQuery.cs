using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Queries;

public record GetQualityParameterMasterByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<QualityParameterMasterRecordDto>>;

public sealed class GetQualityParameterMasterByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetQualityParameterMasterByIdQuery, Result<QualityParameterMasterRecordDto>>
{
    public async Task<Result<QualityParameterMasterRecordDto>> Handle(GetQualityParameterMasterByIdQuery request, CancellationToken ct)
    {
        var query = context.QualityParameterMaster.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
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
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<QualityParameterMasterRecordDto>.Success(dto)
            : Result<QualityParameterMasterRecordDto>.Failure("QualityParameterMaster record not found.");
    }
}