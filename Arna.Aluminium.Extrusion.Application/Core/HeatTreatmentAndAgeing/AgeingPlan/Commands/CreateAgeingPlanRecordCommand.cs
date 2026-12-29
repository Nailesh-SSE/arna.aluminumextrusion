using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Commands;

public record CreateAgeingPlanRecordCommand(AgeingPlanRecordDto Dto, int BranchId, int PlantId, int UserId) : IRequest<Result<int>>;

public sealed class CreateAgeingPlanRecordCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateAgeingPlanRecordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateAgeingPlanRecordCommand request, CancellationToken ct)
    {
        var scope = await DownstreamScopeHelper.ResolveAndValidateScopeAsync(context, request.BranchId, request.PlantId, ct);
        if (!scope.Ok) return Result<int>.Failure(scope.Error);

        var entity = new Domain.Entities.Core.AgeingPlan
        {
            CompanyId = scope.CompanyId,
            BranchId = request.BranchId,
            PlantId = request.PlantId,
            PlanNo = request.Dto.PlanNo,
            ProfileId = request.Dto.ProfileId,
            TemperId = request.Dto.TemperId,
            MachineProcessMappingId = request.Dto.MachineProcessMappingId,
            TargetTemperature = request.Dto.TargetTemperature,
            SoakTimeMinutes = request.Dto.SoakTimeMinutes,
            PlanDate = request.Dto.PlanDate,
            StatusId = request.Dto.StatusId,
            AgeingType = request.Dto.AgeingType,
            RampRate = request.Dto.RampRate,
            CoolingMethod = request.Dto.CoolingMethod,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.UserId,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = request.UserId,
            UpdatedOn = DateTime.UtcNow
        };

        context.AgeingPlan.Add(entity);
        await context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id, "AgeingPlan created successfully.");
    }
}