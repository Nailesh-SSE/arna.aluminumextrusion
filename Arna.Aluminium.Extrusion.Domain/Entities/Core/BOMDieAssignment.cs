using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BOMDieAssignment : BaseEntity
{
    public int BillOfMaterialId { get; set; }
    public int DieId { get; set; }
    public int PriorityNo { get; set; } = 1;
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EffectiveTo { get; set; }
    public bool IsDefault { get; set; } = false;
}
