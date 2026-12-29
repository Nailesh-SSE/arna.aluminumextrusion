using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProductionOperationDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int ProductionOrderItemId { get; set; }
    public int ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public int LineNo { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int ProcessRouteStepId { get; set; }
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public string ProcessCode { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int? MachineId { get; set; }
    public string? MachineCode { get; set; }
    public string? MachineName { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
    public DateTime? ActualStart { get; set; }
    public DateTime? ActualEnd { get; set; }
    public string? ScheduleStatus { get; set; }
    public int? VarianceMinutes { get; set; }
    public string? StartScheduleStatus { get; set; }
    public string? FinishScheduleStatus { get; set; }
    public int? StartVarianceMinutes { get; set; }
    public int? FinishVarianceMinutes { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public byte[]? RowVersion { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public List<ProductionOperationOperatorDto> Operators { get; set; } = new();
}

public class ProductionOperationOperatorDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOperationId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string RoleType { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsActive { get; set; }
}
