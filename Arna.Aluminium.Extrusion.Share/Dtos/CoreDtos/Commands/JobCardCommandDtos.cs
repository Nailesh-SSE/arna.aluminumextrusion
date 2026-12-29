using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateJobCardDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderId { get; set; }
    public string JobCardNo { get; set; } = string.Empty;
    public int? AssignedUserId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int? TeamHeadUserId { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<JobCardOperationItemDto> Operations { get; set; } = new();
    public List<JobCardWorkerItemDto> Workers { get; set; } = new();
}

public class UpdateJobCardDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderId { get; set; }
    public string JobCardNo { get; set; } = string.Empty;
    public int? AssignedUserId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int? TeamHeadUserId { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public byte[]? RowVersion { get; set; }
    public List<JobCardOperationItemDto> Operations { get; set; } = new();
    public List<JobCardWorkerItemDto> Workers { get; set; } = new();
}

public class JobCardOperationItemDto
{
    public int Id { get; set; }
    public int ProductionOperationId { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class JobCardWorkerItemDto
{
    public int Id { get; set; }
    public int? ProductionOperationId { get; set; }
    public int UserId { get; set; }
    public string RoleType { get; set; } = "WORKER";
    public int? AssignedByUserId { get; set; }
    public decimal? AllocatedQuantity { get; set; }
    public bool IsActive { get; set; } = true;
}
