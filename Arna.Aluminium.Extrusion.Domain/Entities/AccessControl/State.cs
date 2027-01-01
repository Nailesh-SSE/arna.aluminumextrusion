using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class State : BaseEntity
{
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }
    public string CountryCode { get; set; } = "IN";
    public string StateCode { get; set; } = string.Empty;
    public string StateName { get; set; } = string.Empty;
}
