using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class Customer : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string ContactPersonName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNo { get; set; }
    public string? GSTNo { get; set; }
}
