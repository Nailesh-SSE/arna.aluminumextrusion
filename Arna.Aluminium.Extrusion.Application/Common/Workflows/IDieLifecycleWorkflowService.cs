using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

/// <summary>
/// Single owner of Die Blueprint <-> Die Preparation <-> Die Trial <-> DieMaster lifecycle transitions.
/// </summary>
public interface IDieLifecycleWorkflowService
{
    Task<Result> HandleBluePrintReadyForPreparationAsync(DieBluePrints bluePrint, int userId, CancellationToken cancellationToken = default);
    Task<Result> HandlePreparationReadyForTrialAsync(DiePreparation preparation, int userId, CancellationToken cancellationToken = default);
    Task<Result> HandleTrialOutcomeAsync(DieTrial trial, int userId, CancellationToken cancellationToken = default);
    Task<Result> HandleWashingTransitionAsync(
        DiePreparation preparation,
        bool isBrokenDuringWashing,
        bool markCompleted,
        string? breakdownReason,
        int userId,
        CancellationToken cancellationToken = default);
}
