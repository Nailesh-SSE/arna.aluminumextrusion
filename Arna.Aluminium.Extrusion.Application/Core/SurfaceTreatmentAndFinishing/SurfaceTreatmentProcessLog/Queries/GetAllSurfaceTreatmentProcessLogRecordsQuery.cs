using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Queries;

public record GetAllSurfaceTreatmentProcessLogRecordsQuery(int BranchId = 0, int PlantId = 0, int CompanyId = 0)
    : IRequest<List<SurfaceTreatmentProcessLogRecordDto>>;

public sealed class GetAllSurfaceTreatmentProcessLogRecordsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllSurfaceTreatmentProcessLogRecordsQuery, List<SurfaceTreatmentProcessLogRecordDto>>
{
    public async Task<List<SurfaceTreatmentProcessLogRecordDto>> Handle(GetAllSurfaceTreatmentProcessLogRecordsQuery request, CancellationToken ct)
    {
        var query = context.SurfaceTreatmentProcessLog.AsNoTracking().Where(e => !e.IsDelete);
        if (request.CompanyId > 0) query = query.Where(e => e.CompanyId == request.CompanyId);
        if (request.BranchId > 0) query = query.Where(e => e.BranchId == request.BranchId);
        if (request.PlantId > 0) query = query.Where(e => e.PlantId == request.PlantId);

        return await query.OrderByDescending(e => e.Id)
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
            }).Take(500).ToListAsync(ct);
    }
}