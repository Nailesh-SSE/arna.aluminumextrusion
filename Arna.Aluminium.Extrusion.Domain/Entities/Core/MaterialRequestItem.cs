using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MaterialRequestItem : BaseEntity
{
    public int MaterialRequestId { get; set; }
    public int LineNo { get; set; }
    public int? ProductionOrderItemId { get; set; }
    public int? BillOfMaterialItemId { get; set; }
    public int ItemId { get; set; }
    public int? AlloyId { get; set; }
    public decimal? RequestedQuantity { get; set; }
    public int UomId { get; set; }
    public decimal? RequestedWeight { get; set; }
    public int? RequiredByProcessId { get; set; }
    public DateTime? RequiredByDate { get; set; }
    public int Priority { get; set; } = 1;
    public string? Remarks { get; set; }
}

