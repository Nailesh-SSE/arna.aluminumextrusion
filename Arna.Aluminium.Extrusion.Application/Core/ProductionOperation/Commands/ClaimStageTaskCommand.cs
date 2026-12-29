using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;

public record ClaimStageTaskCommand(string StageType, int RecordId, int UserId) : IRequest<Result>;

public class ClaimStageTaskCommandHandler : IRequestHandler<ClaimStageTaskCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider? _dateTime;

    public ClaimStageTaskCommandHandler(IApplicationDbContext context, IDateTimeProvider? dateTime = null)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<Result> Handle(ClaimStageTaskCommand request, CancellationToken cancellationToken)
    {
        if (request.RecordId <= 0 || request.UserId <= 0 || string.IsNullOrWhiteSpace(request.StageType))
            return Result.Failure("Stage Type, Record ID, and User ID are required.");

        var now = _dateTime?.UtcNow ?? DateTime.UtcNow;
        var stage = request.StageType.Trim().ToUpperInvariant();

        try
        {
            switch (stage)
            {
                case "BILLET_HEATING":
                {
                    var entity = await _context.BilletHeatingCharge
                        .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete && e.IsActive, cancellationToken);
                    if (entity == null) return Result.Failure("Billet Heating Charge not found.");

                    var statusCode = await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.Id == entity.StatusId)
                        .Select(s => s.StatusCode)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (statusCode != "DRAFT" && statusCode != "HEATING")
                        return Result.Failure($"Cannot claim Heating Charge '{entity.ChargeNo}' in status '{statusCode}'.");

                    if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.UserId)
                        return Result.Failure(await BuildClaimConflictMessageAsync(entity.ClaimedByUserId.Value, cancellationToken));

                    entity.ClaimedByUserId = request.UserId;
                    entity.ClaimedAtUtc ??= now;
                    entity.OperatorUserId = request.UserId;
                    entity.UpdatedBy = request.UserId;
                    entity.UpdatedOn = now;
                    break;
                }
                case "EXTRUSION_RUN":
                {
                    var entity = await _context.ExtrusionRun
                        .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete && e.IsActive, cancellationToken);
                    if (entity == null) return Result.Failure("Extrusion Run not found.");

                    var statusCode = await _context.StatusMaster.AsNoTracking()
                        .Where(s => s.Id == entity.StatusId)
                        .Select(s => s.StatusCode)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (statusCode != "DRAFT" && statusCode != "RUNNING")
                        return Result.Failure($"Cannot claim Extrusion Run '{entity.RunNo}' in status '{statusCode}'.");

                    if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.UserId)
                        return Result.Failure(await BuildClaimConflictMessageAsync(entity.ClaimedByUserId.Value, cancellationToken));

                    entity.ClaimedByUserId = request.UserId;
                    entity.ClaimedAtUtc ??= now;
                    entity.OperatorUserId = request.UserId;
                    entity.UpdatedBy = request.UserId;
                    entity.UpdatedOn = now;
                    break;
                }
                case "COOLING_LOG":
                {
                    var entity = await _context.CoolingLog
                        .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete && e.IsActive, cancellationToken);
                    if (entity == null) return Result.Failure("Cooling Log not found.");
                    if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
                        return Result.Failure("Cannot claim Cooling Log because it is already completed.");

                    if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.UserId)
                        return Result.Failure(await BuildClaimConflictMessageAsync(entity.ClaimedByUserId.Value, cancellationToken));

                    entity.ClaimedByUserId = request.UserId;
                    entity.ClaimedAtUtc ??= now;
                    entity.OperatorUserId = request.UserId;
                    entity.UpdatedBy = request.UserId;
                    entity.UpdatedOn = now;
                    break;
                }
                case "STRETCHING_LOG":
                {
                    var entity = await _context.StretchingLog
                        .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete && e.IsActive, cancellationToken);
                    if (entity == null) return Result.Failure("Stretching Log not found.");
                    if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
                        return Result.Failure("Cannot claim Stretching Log because it is already completed.");

                    if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.UserId)
                        return Result.Failure(await BuildClaimConflictMessageAsync(entity.ClaimedByUserId.Value, cancellationToken));

                    entity.ClaimedByUserId = request.UserId;
                    entity.ClaimedAtUtc ??= now;
                    entity.OperatorUserId = request.UserId;
                    entity.UpdatedBy = request.UserId;
                    entity.UpdatedOn = now;
                    break;
                }
                case "CUTTING_LOG":
                {
                    var entity = await _context.CuttingLog
                        .FirstOrDefaultAsync(e => e.Id == request.RecordId && !e.IsDelete && e.IsActive, cancellationToken);
                    if (entity == null) return Result.Failure("Cutting Log not found.");
                    if (entity.EndTime.HasValue || entity.IsFinalConfirmation)
                        return Result.Failure("Cannot claim Cutting Log because it is already completed.");

                    if (entity.ClaimedByUserId.HasValue && entity.ClaimedByUserId.Value != request.UserId)
                        return Result.Failure(await BuildClaimConflictMessageAsync(entity.ClaimedByUserId.Value, cancellationToken));

                    entity.ClaimedByUserId = request.UserId;
                    entity.ClaimedAtUtc ??= now;
                    entity.OperatorUserId = request.UserId;
                    entity.UpdatedBy = request.UserId;
                    entity.UpdatedOn = now;
                    break;
                }
                default:
                    return Result.Failure($"Unsupported stage type '{request.StageType}'.");
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success("Task claimed successfully.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure("This task was just claimed by another worker. Please refresh and try again.");
        }
    }

    private async Task<string> BuildClaimConflictMessageAsync(int claimedUserId, CancellationToken cancellationToken)
    {
        var name = await _context.Users.AsNoTracking()
            .Where(u => u.Id == claimedUserId)
            .Select(u => (u.FirstName + " " + (u.LastName ?? "")).Trim())
            .FirstOrDefaultAsync(cancellationToken);
        return $"This task is currently claimed and in progress by {(string.IsNullOrWhiteSpace(name) ? $"User #{claimedUserId}" : name)}.";
    }
}
