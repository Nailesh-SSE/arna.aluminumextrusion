using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class JobCardDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public string JobCardNo { get; set; } = string.Empty;
    public int? AssignedUserId { get; set; }
    public string? AssignedUserName { get; set; }
    public int? SupervisorUserId { get; set; }
    public string? SupervisorUserName { get; set; }
    public int? TeamHeadUserId { get; set; }
    public string? TeamHeadUserName { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
    public DateTime? ActualStart { get; set; }
    public DateTime? ActualEnd { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public byte[]? RowVersion { get; set; }
    public bool CanEdit { get; set; } = true;
    public bool CanDelete { get; set; } = true;
    public bool CanToggleActive { get; set; } = true;
    public string? ActionLockReason { get; set; }
    public List<JobCardOperationDto> Operations { get; set; } = new();
    public List<JobCardWorkerDto> Workers { get; set; } = new();
}

public class JobCardWorkerDto
{
    public int Id { get; set; }
    public int JobCardId { get; set; }
    public int? ProductionOperationId { get; set; }
    public string? OperationSummary { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string RoleType { get; set; } = "WORKER";
    public int? AssignedByUserId { get; set; }
    public string? AssignedByUserName { get; set; }
    public decimal? AllocatedQuantity { get; set; }
    public bool IsActive { get; set; }
}

public class JobCardOperationDto
{
    public int Id { get; set; }
    public int JobCardId { get; set; }
    public int ProductionOperationId { get; set; }
    public string OperationSummary { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public int SequenceNo { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
