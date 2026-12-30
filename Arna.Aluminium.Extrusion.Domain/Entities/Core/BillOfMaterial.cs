using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BillOfMaterial : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BOMCode { get; set; } = string.Empty;
    public string BOMName { get; set; } = string.Empty;
    public int ParentItemId { get; set; }
    public int? ProfileId { get; set; }
    public int VersionNo { get; set; } = 1;
    public decimal BaseQuantity { get; set; } = 1000m;
    public int BaseUomId { get; set; }
    public int? ProcessRouteId { get; set; }
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EffectiveTo { get; set; }
    public int StatusId { get; set; }
    public bool IsDefault { get; set; } = false;
}
