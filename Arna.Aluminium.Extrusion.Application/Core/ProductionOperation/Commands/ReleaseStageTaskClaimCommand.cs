using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

public record ReleaseStageTaskClaimCommand(string StageType, int RecordId, int ActorUserId, bool AllowOverrideOtherUsers = false) : IRequest<Result>;

public class ReleaseStageTaskClaimCommandHandler : IRequestHandler<ReleaseStageTaskClaimCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider? _dateTime;

    public ReleaseStageTaskClaimCommandHandler(IApplicationDbContext context, IDateTimeProvider? dateTime = null)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(ReleaseStageTaskClaimCommand request, CancellationToken cancellationToken)
    {
        if (request.RecordId <= 0 || request.ActorUserId <= 0 || string.IsNullOrWhiteSpace(request.StageType))
            return Result.Failure("Stage Type, Record ID, and Actor User ID are required.");

        var now = _dateTime?.UtcNow ?? DateTime.UtcNow;
        var stage = request.StageType.Trim().ToUpperInvariant();

        switch (stage)
        {
            case "BILLET_HEATING":
            {
                var entity = await _context.BilletHeatingCharge
                    .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete, cancellationToken);
                if (entity == null) return Result.Failure("Billet Heating Charge not found.");

                var statusCode = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.Id == entity.StatusId)
                    .Select(s => s.StatusCode)
                    .FirstOrDefaultAsync(cancellationToken);
                if (statusCode == "COMPLETED" || statusCode == "CANCELLED")
                    return Result.Failure("Completed or cancelled Heating Charge claims cannot be released.");

                if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.ActorUserId && !request.AllowOverrideOtherUsers)
                    return Result.Failure("Only a supervisor/admin or the claiming worker can release this claim.");

                entity.ClaimedByUserId = null;
                entity.ClaimedAtUtc = null;
                entity.UpdatedBy = request.ActorUserId;
                entity.UpdatedOn = now;
                break;
            }
            case "EXTRUSION_RUN":
            {
                var entity = await _context.ExtrusionRun
                    .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete, cancellationToken);
                if (entity == null) return Result.Failure("Extrusion Run not found.");

                var statusCode = await _context.StatusMaster.AsNoTracking()
                    .Where(s => s.Id == entity.StatusId)
                    .Select(s => s.StatusCode)
                    .FirstOrDefaultAsync(cancellationToken);
                if (statusCode == "COMPLETED" || statusCode == "CANCELLED")
                    return Result.Failure("Completed or cancelled Extrusion Run claims cannot be released.");

                if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.ActorUserId && !request.AllowOverrideOtherUsers)
                    return Result.Failure("Only a supervisor/admin or the claiming worker can release this claim.");

                entity.ClaimedByUserId = null;
                entity.ClaimedAtUtc = null;
                entity.UpdatedBy = request.ActorUserId;
                entity.UpdatedOn = now;
                break;
            }
            case "COOLING_LOG":
            {
                var entity = await _context.CoolingLog
                    .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete, cancellationToken);
                if (entity == null) return Result.Failure("Cooling Log not found.");
                if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
                    return Result.Failure("Completed Cooling Log claims cannot be released.");

                if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.ActorUserId && !request.AllowOverrideOtherUsers)
                    return Result.Failure("Only a supervisor/admin or the claiming worker can release this claim.");

                entity.ClaimedByUserId = null;
                entity.ClaimedAtUtc = null;
                entity.UpdatedBy = request.ActorUserId;
                entity.UpdatedOn = now;
                break;
            }
            case "STRETCHING_LOG":
            {
                var entity = await _context.StretchingLog
                    .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete, cancellationToken);
                if (entity == null) return Result.Failure("Stretching Log not found.");
                if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
                    return Result.Failure("Completed Stretching Log claims cannot be released.");

                if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.ActorUserId && !request.AllowOverrideOtherUsers)
                    return Result.Failure("Only a supervisor/admin or the claiming worker can release this claim.");

                entity.ClaimedByUserId = null;
                entity.ClaimedAtUtc = null;
                entity.UpdatedBy = request.ActorUserId;
                entity.UpdatedOn = now;
                break;
            }
            case "CUTTING_LOG":
            {
                var entity = await _context.CuttingLog
                    .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete, cancellationToken);
                if (entity == null) return Result.Failure("Cutting Log not found.");
                if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
                    return Result.Failure("Completed Cutting Log claims cannot be released.");

                if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.ActorUserId && !request.AllowOverrideOtherUsers)
                    return Result.Failure("Only a supervisor/admin or the claiming worker can release this claim.");

                entity.ClaimedByUserId = null;
                entity.ClaimedAtUtc = null;
                entity.UpdatedBy = request.ActorUserId;
                entity.UpdatedOn = now;
                break;
            }
            default:
                return Result.Failure($"Unsupported stage type '{request.StageType}'.");
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Task claim released successfully.");
    }
}
