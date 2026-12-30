using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class InwardReturn : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string ReturnNo { get; set; } = string.Empty;
    public string ReturnType { get; set; } = "MATERIAL_RETURN"; // MATERIAL_RETURN | DIE_VENDOR_RETURN
    public int? QualityCheckId { get; set; }
    public int SupplierId { get; set; }
    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
    public DateTime? DispatchedDate { get; set; }
    public string? VehicleNumber { get; set; }
    public string? GatePassNo { get; set; }
    public int StatusId { get; set; }
    public int? ApprovedByUserId { get; set; }
    public string? Remarks { get; set; }
}
