using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MaterialIssue : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string IssueNo { get; set; } = string.Empty;
    public int? MaterialRequestId { get; set; }
    public int? ProductionOrderId { get; set; }
    public int IssuedByUserId { get; set; }
    public DateTime IssueDateTime { get; set; } = DateTime.UtcNow;
    public int StatusId { get; set; }
    public string? Remarks { get; set; }
}

