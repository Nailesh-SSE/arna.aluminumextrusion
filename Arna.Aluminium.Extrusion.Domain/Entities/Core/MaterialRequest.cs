using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MaterialRequest : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string RequestNo { get; set; } = string.Empty;
    public int? ProductionOrderId { get; set; }
    public int RequestedByUserId { get; set; }
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public int StatusId { get; set; }
    public string? Remarks { get; set; }
}

