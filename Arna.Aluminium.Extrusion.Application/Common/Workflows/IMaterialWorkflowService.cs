using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

public record MaterialIssueLineAdjustment(
    int MaterialIssueItemId,
    int IssuedPieces,
    decimal? IssuedWeightKg,
    int? RawMaterialLotId,
    int? WarehouseLocationId);

/// <summary>
/// Single owner of stock-checked MaterialReservation splits, MaterialRequest submission guards, and MaterialIssue splits.
/// </summary>
public interface IMaterialWorkflowService
{
    Task<Result> ReserveAvailableStockWithSplitAsync(
        int reservationId,
        int? requestedReservePieces,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result> ValidateMaterialRequestSubmissionAsync(
        int materialRequestId,
        CancellationToken cancellationToken = default);

    Task<Result> PostMaterialIssueWithSplitAsync(
        int materialIssueId,
        IReadOnlyList<MaterialIssueLineAdjustment> lineAdjustments,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result> ReleaseReservationsOnDeactivateAsync(
        int? reservationId,
        int? materialRequestId,
        int userId,
        CancellationToken cancellationToken = default);
}
