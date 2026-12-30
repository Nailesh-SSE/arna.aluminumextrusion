using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class Uom : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string UomName { get; set; } = string.Empty;
    public string UomCategory { get; set; } = string.Empty;
    public bool IsBaseUnit { get; set; } = false;
    public decimal ConversionFactorToBase { get; set; }
}
