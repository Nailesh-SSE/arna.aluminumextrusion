using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.Core.JobCard.Commands;

internal sealed class JobCardEligibility(IApplicationDbContext context, int branchId, int plantId, int productionOrderId)
{
    private sealed record OrderLine(int Id, decimal PlannedQuantity, int UomId);

    public async Task<Result<string>> ValidateAsync(
        int statusId,
        bool isActive,
        bool isStartingWork,
        IEnumerable<int> operationIds,
        List<JobCardWorkerItemDto> workers,
        CancellationToken cancellationToken)
    {
        var orderNumber = await context.ProductionOrder.AsNoTracking()
            .Where(order => order.Id == productionOrderId && order.BranchId == branchId && order.PlantId == plantId)
            .Where(order => order.IsActive && !order.IsDelete)
            .Select(order => order.ProductionOrderNo)
            .SingleOrDefaultAsync(cancellationToken);
        if (orderNumber == null)
            return Result<string>.Failure("Production order not found in this plant.");

        var statusCode = await context.StatusMaster.AsNoTracking()
            .Where(status => status.Id == statusId && status.BranchId == branchId && status.StatusGroup == "JOB_CARD")
            .Where(status => status.IsActive && !status.IsDelete)
            .Select(status => status.StatusCode)
            .SingleOrDefaultAsync(cancellationToken);
        if (statusCode == null)
            return Result<string>.Failure("Invalid job card status.");

        var orderLines = await context.ProductionOrderItem.AsNoTracking()
            .Where(line => line.ProductionOrderId == productionOrderId && line.IsActive && !line.IsDelete)
            .Select(line => new OrderLine(line.Id, line.PlannedQuantity, line.UomId))
            .ToListAsync(cancellationToken);

        var assignedOperations = workers.Where(worker => worker.ProductionOperationId.HasValue)
            .Select(worker => worker.ProductionOperationId!.Value);
        var selectedOperations = operationIds.Concat(assignedOperations).Distinct().ToArray();
        var orderLineIds = orderLines.Select(line => line.Id).ToArray();
        var lineByOperation = await GetOperationLinesAsync(selectedOperations, orderLineIds, cancellationToken);
        if (lineByOperation.Count != selectedOperations.Length)
            return Result<string>.Failure("Select active operations belonging to the production order.");

        var quotaCheck = ValidateWorkerQuotas(workers, orderLines, lineByOperation);
        if (!quotaCheck.IsSuccess)
            return Result<string>.Failure(quotaCheck.Message);

        if (!isActive || statusCode is "DRAFT" or "CANCELLED")
            return Result<string>.Success(statusCode);

        var requiredLines = selectedOperations.Length == 0 ? orderLineIds.ToHashSet() : lineByOperation.Values.ToHashSet();
        var material = new IssuedMaterialQuery(context, branchId, plantId, productionOrderId);
        var available = await material.GetAvailableLinesAsync(orderLineIds,
            subtractHeatingAllocations: isStartingWork, allowLegacyIssueWithoutRequest: false, cancellationToken);

        if (requiredLines.Count == 0 || !requiredLines.IsSubsetOf(available.Select(line => line.ProductionOrderItemId)))
            return Result<string>.Failure($"Material is not issued for order: {orderNumber}", "MATERIAL_NOT_ISSUED");

        return Result<string>.Success(statusCode);
    }

    private Task<Dictionary<int, int>> GetOperationLinesAsync(
        int[] selectedOperations, int[] orderLineIds, CancellationToken cancellationToken)
    {
        return context.ProductionOperation.AsNoTracking()
            .Where(operation => operation.BranchId == branchId && operation.PlantId == plantId)
            .Where(operation => operation.IsActive && !operation.IsDelete)
            .Where(operation => selectedOperations.Contains(operation.Id) && orderLineIds.Contains(operation.ProductionOrderItemId))
            .ToDictionaryAsync(operation => operation.Id, operation => operation.ProductionOrderItemId, cancellationToken);
    }

    private static Result ValidateWorkerQuotas(
        IEnumerable<JobCardWorkerItemDto> workers,
        List<OrderLine> orderLines,
        IReadOnlyDictionary<int, int> lineByOperation)
    {
        var activeWorkers = workers.Where(worker => worker.IsActive && worker.UserId > 0);
        foreach (var assignments in activeWorkers.GroupBy(worker => worker.ProductionOperationId))
        {
            if (assignments.Select(worker => worker.UserId).Distinct().Count() != assignments.Count())
                return Result.Failure("A worker cannot be assigned twice to the same operation.");

            if (assignments.All(worker => !worker.AllocatedQuantity.HasValue)) continue;
            if (assignments.Any(worker => worker.AllocatedQuantity is null or <= 0))
                return Result.Failure("Use either shared work or positive quantities for every worker on an operation.");

            var targets = assignments.Key is int operationId
                ? orderLines.Where(line => line.Id == lineByOperation[operationId])
                : orderLines;
            if (targets.Select(line => line.UomId).Distinct().Count() != 1)
                return Result.Failure("Assign quotas within a single unit of measure.");

            var plannedQuantity = targets.Sum(line => line.PlannedQuantity);
            if (assignments.Sum(worker => worker.AllocatedQuantity) > plannedQuantity)
                return Result.Failure($"Sum of worker allocated quantities exceeds planned order quantity ({plannedQuantity:0.###}).");
        }
        return Result.Success();
    }
}
