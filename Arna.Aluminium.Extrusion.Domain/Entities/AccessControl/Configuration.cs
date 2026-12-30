using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class Configuration : BaseEntity
{
    public string? Configkey { get; set; }
    public string? ConfigName { get; set; }
    public string? ConfigValue { get; set; }
    public string? Description { get; set; }
    public int? CompanyId { get; set; }
    public int? BranchId { get; set; }
}

