using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProductionOrder : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public int? SalesOrderId { get; set; }
    public string OrderType { get; set; } = string.Empty;
    public DateTime? PlannedStartDateTime { get; set; }
    public DateTime? PlannedFinishDateTime { get; set; }
    public int StatusId { get; set; }
    public int? ReleasedByUserId { get; set; }
    public DateTime? ReleasedOn { get; set; }
    public string? Remarks { get; set; }
}

