using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProductionRejection : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int ProductionOperationId { get; set; }
    public int? OperatorUserId { get; set; }
    public int ReasonCodeId { get; set; }
    public decimal RejectedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal RejectedWeight { get; set; }
    public DateTime RejectionDateTime { get; set; } = DateTime.UtcNow;
    public string DispositionType { get; set; } = "SCRAP";
    public string? Remarks { get; set; }
}
