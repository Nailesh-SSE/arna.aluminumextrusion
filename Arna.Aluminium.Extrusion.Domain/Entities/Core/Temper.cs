using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class Temper : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string TemperCode { get; set; } = string.Empty;
    public string TemperName { get; set; } = string.Empty;
    public string? TemperType { get; set; }
    public string? Description { get; set; }
}
