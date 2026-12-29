using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Queries;

public record GetSurfaceTreatmentProcessLogByIdQuery(int Id, int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<Result<SurfaceTreatmentProcessLogRecordDto>>;

public sealed class GetSurfaceTreatmentProcessLogByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSurfaceTreatmentProcessLogByIdQuery, Result<SurfaceTreatmentProcessLogRecordDto>>
{
    public async Task<Result<SurfaceTreatmentProcessLogRecordDto>> Handle(GetSurfaceTreatmentProcessLogByIdQuery request, CancellationToken ct)
    {
        var query = context.SurfaceTreatmentProcessLog.AsNoTracking().Where(e => e.Id == request.Id && !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        var dto = await query
            .Select(e => new SurfaceTreatmentProcessLogRecordDto
            {
                Id = e.Id,
                CompanyId = e.CompanyId,
                BranchId = e.BranchId,
                PlantId = e.PlantId,
                SurfaceTreatmentOrderId = e.SurfaceTreatmentOrderId,
                MachineId = e.MachineId,
                SequenceNo = e.SequenceNo,
                TreatmentMasterId = e.TreatmentMasterId,
                OperatorUserId = e.OperatorUserId,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                InputQuantity = e.InputQuantity,
                OutputQuantity = e.OutputQuantity,
                InputWeight = e.InputWeight,
                OutputWeight = e.OutputWeight,
                ParameterData = e.ParameterData,
                StatusId = e.StatusId,
                SurfaceTreatmentItemId = e.SurfaceTreatmentItemId,
                IsActive = e.IsActive
            }).FirstOrDefaultAsync(ct);

        return dto != null
            ? Result<SurfaceTreatmentProcessLogRecordDto>.Success(dto)
            : Result<SurfaceTreatmentProcessLogRecordDto>.Failure("SurfaceTreatmentProcessLog record not found.");
    }
}