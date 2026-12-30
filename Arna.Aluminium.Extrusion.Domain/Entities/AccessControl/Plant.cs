using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class Plant : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public string? Address1 { get; set; }
    public int? StateId { get; set; }
    public string? City { get; set; }
    public string? Pincode { get; set; }
}
