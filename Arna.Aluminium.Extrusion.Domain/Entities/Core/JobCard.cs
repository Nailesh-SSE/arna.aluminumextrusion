using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class JobCard : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderId { get; set; }
    public string JobCardNo { get; set; } = string.Empty;
    public int? AssignedUserId { get; set; }
    public int? SupervisorUserId { get; set; }
    public int? TeamHeadUserId { get; set; }
    public int StatusId { get; set; }

    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[]? RowVersion { get; set; }
}
