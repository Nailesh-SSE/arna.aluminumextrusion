using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class StatusMaster : BaseEntity
{
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string StatusGroup { get; set; } = string.Empty;
    public string? Description { get; set; }
}
