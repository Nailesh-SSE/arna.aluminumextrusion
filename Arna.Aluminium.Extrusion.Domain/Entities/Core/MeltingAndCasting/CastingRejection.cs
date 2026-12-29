using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class CastingRejection : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int CastingBatchId { get; set; }
    public int ReasonCodeId { get; set; }
    public decimal RejectionWeight { get; set; }
    public DateTime RejectionDate { get; set; }
}
