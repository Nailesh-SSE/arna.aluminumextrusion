using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BilletCastMaster : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BilletCode { get; set; } = string.Empty;
    public int AlloyId { get; set; }
    public decimal DiameterMm { get; set; }
    public decimal? StandardLengthMm { get; set; }
    public string? Description { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
