namespace Arna.Aluminium.Extrusion.Application.Common.Workflows;

public sealed record WorkflowCapability(
    bool CanEdit,
    bool CanDelete,
    bool CanToggleActive,
    string? ActionLockReason = null);

/// <summary>
/// Single source of truth for Edit/Delete/IsActive capability flags across Flow 1 and Flow 2 stages.
/// </summary>
public interface IWorkflowGuardService
{
    // Flow 1
    Task<WorkflowCapability> GetSalesOrderCapabilityAsync(int salesOrderId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetSalesOrderCapabilitiesAsync(IReadOnlyCollection<int> salesOrderIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetTechnicalReviewCapabilityAsync(int reviewId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetTechnicalReviewCapabilitiesAsync(IReadOnlyCollection<int> reviewIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetDieBluePrintsCapabilityAsync(int bluePrintId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetDieBluePrintsCapabilitiesAsync(IReadOnlyCollection<int> bluePrintIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetDiePreparationCapabilityAsync(int preparationId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetDiePreparationCapabilitiesAsync(IReadOnlyCollection<int> preparationIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetDieTrialCapabilityAsync(int trialId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetDieTrialCapabilitiesAsync(IReadOnlyCollection<int> trialIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetProductionOrderCapabilityAsync(int productionOrderId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetProductionOrderCapabilitiesAsync(IReadOnlyCollection<int> productionOrderIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetMaterialReservationCapabilityAsync(int reservationId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetMaterialReservationCapabilitiesAsync(IReadOnlyCollection<int> reservationIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetMaterialRequestCapabilityAsync(int requestId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetMaterialRequestCapabilitiesAsync(IReadOnlyCollection<int> requestIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetMaterialIssueCapabilityAsync(int issueId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetMaterialIssueCapabilitiesAsync(IReadOnlyCollection<int> issueIds, CancellationToken cancellationToken = default);

    // Flow 2 (Module 07 Shop-Floor Execution)
    Task<WorkflowCapability> GetProductionOperationCapabilityAsync(int operationId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetProductionOperationCapabilitiesAsync(IReadOnlyCollection<int> operationIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetJobCardCapabilityAsync(int jobCardId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetJobCardCapabilitiesAsync(IReadOnlyCollection<int> jobCardIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetBilletHeatingCapabilityAsync(int heatingChargeId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetBilletHeatingCapabilitiesAsync(IReadOnlyCollection<int> heatingChargeIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetExtrusionRunCapabilityAsync(int extrusionRunId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetExtrusionRunCapabilitiesAsync(IReadOnlyCollection<int> extrusionRunIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetCoolingLogCapabilityAsync(int coolingLogId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetCoolingLogCapabilitiesAsync(IReadOnlyCollection<int> coolingLogIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetStretchingLogCapabilityAsync(int stretchingLogId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetStretchingLogCapabilitiesAsync(IReadOnlyCollection<int> stretchingLogIds, CancellationToken cancellationToken = default);

    Task<WorkflowCapability> GetCuttingLogCapabilityAsync(int cuttingLogId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, WorkflowCapability>> GetCuttingLogCapabilitiesAsync(IReadOnlyCollection<int> cuttingLogIds, CancellationToken cancellationToken = default);
}
