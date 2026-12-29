using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateProductionOperationDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderItemId { get; set; }
    public int ProcessRouteStepId { get; set; }
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public int? MachineId { get; set; }
    public int StatusId { get; set; }
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<ProductionOperationOperatorItemDto> Operators { get; set; } = new();
}

public class UpdateProductionOperationDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderItemId { get; set; }
    public int ProcessRouteStepId { get; set; }
    public int SequenceNo { get; set; }
    public int ProcessId { get; set; }
    public int? MachineId { get; set; }
    public int StatusId { get; set; }
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedEnd { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public List<ProductionOperationOperatorItemDto> Operators { get; set; } = new();
}

public class ProductionOperationOperatorItemDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string RoleType { get; set; } = "PRIMARY_OPERATOR";
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsActive { get; set; } = true;
}
