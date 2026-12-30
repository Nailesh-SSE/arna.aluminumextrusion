using System.ComponentModel.DataAnnotations.Schema;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ReasonCode : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int? PlantId { get; set; }
    public string ReasonType { get; set; } = string.Empty;
    
    [Column("ReasonCode")]
    public string Code { get; set; } = string.Empty;
    
    public string ReasonName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
