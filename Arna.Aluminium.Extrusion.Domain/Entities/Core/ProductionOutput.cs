using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProductionOutput : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionBatchId { get; set; }
    public int ProductionOperationId { get; set; }
    public int? OperatorUserId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime OutputDateTime { get; set; } = DateTime.UtcNow;
    public int? WarehouseLocationId { get; set; }
    public int StatusId { get; set; }
}
