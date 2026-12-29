using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class PackingSpecificationMaterial : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int PackingSpecificationId { get; set; }
    public int PackingMaterialId { get; set; }
    public int SequenceNo { get; set; }
    public decimal QuantityPerBundle { get; set; }
    public int UomId { get; set; }
    public bool IsMandatory { get; set; }
    public string? MaterialInstruction { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
